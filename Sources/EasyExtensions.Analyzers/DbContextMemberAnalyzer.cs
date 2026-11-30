using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EasyExtensions.Analyzers
{
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class DbContextMemberAnalyzer : DiagnosticAnalyzer
	{
		private const string EfNamespace = "Microsoft.EntityFrameworkCore";

		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
			[DiagnosticDescriptors.DbContextMember];

		public override void Initialize(AnalysisContext context)
		{
			context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution();
			context.RegisterSyntaxNodeAction(AnalyzeClass, SyntaxKind.ClassDeclaration);
		}

		private static void AnalyzeClass(SyntaxNodeAnalysisContext context)
		{
			ClassDeclarationSyntax declaration = (ClassDeclarationSyntax)context.Node;
			INamedTypeSymbol? contextType = context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken);
			if (!SymbolHelpers.IsOrInheritsFrom(contextType?.BaseType, EfNamespace, "DbContext", 0))
			{
				return;
			}

			foreach (MemberDeclarationSyntax member in declaration.Members)
			{
				if (!IsAllowed(member, context))
				{
					context.ReportDiagnostic(Diagnostic.Create(
						DiagnosticDescriptors.DbContextMember,
						member.GetFirstToken().GetLocation()));
				}
			}
		}

		private static bool IsAllowed(MemberDeclarationSyntax member, SyntaxNodeAnalysisContext context)
		{
			if (member.Modifiers.Any(SyntaxKind.StaticKeyword))
			{
				return false;
			}

			if (member is ConstructorDeclarationSyntax { Body.Statements.Count: 0 })
			{
				return true;
			}

			TypeSyntax? typeSyntax = member switch
			{
				PropertyDeclarationSyntax property => property.Type,
				FieldDeclarationSyntax field => field.Declaration.Type,
				_ => null
			};

			return typeSyntax is not null &&
				context.SemanticModel.GetTypeInfo(typeSyntax, context.CancellationToken).Type is INamedTypeSymbol type &&
				SymbolHelpers.Matches(type.OriginalDefinition, EfNamespace, "DbSet", 1);
		}
	}
}
