using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EasyExtensions.Analyzers
{
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class EntityPropertyInitializerAnalyzer : DiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
			[DiagnosticDescriptors.EntityPropertyInitializer];

		public override void Initialize(AnalysisContext context)
		{
			context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution();
			context.RegisterSyntaxNodeAction(AnalyzeProperty, SyntaxKind.PropertyDeclaration);
		}

		private static void AnalyzeProperty(SyntaxNodeAnalysisContext context)
		{
			PropertyDeclarationSyntax declaration = (PropertyDeclarationSyntax)context.Node;
			IPropertySymbol? property = context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken);

			if (property is null ||
				property.IsStatic ||
				declaration.Initializer is null ||
				EntityModel.IsNotMapped(property) ||
				!SymbolHelpers.IsEntity(property.ContainingType))
			{
				return;
			}

			string? fix = GetInitializerFix(property, declaration.Initializer.Value);
			if (fix is not null)
			{
				context.ReportDiagnostic(Diagnostic.Create(
					DiagnosticDescriptors.EntityPropertyInitializer,
					declaration.Initializer.GetLocation(),
					fix));
			}
		}

		private static string? GetInitializerFix(
			IPropertySymbol property,
			ExpressionSyntax initializer)
		{
			if (property.NullableAnnotation == NullableAnnotation.NotAnnotated)
			{
				if (!IsByteArray(property.Type) && property.Type.SpecialType != SpecialType.System_String && IsCollection(property.Type))
				{
					return initializer is CollectionExpressionSyntax { Elements.Count: 0 }
						? null
						: $"Use [] or remove the initializer for entity property '{property.Name}'";
				}

				if (property.Type.IsReferenceType)
				{
					return IsNullForgiving(initializer)
						? null
						: $"Use null! or remove the initializer for entity property '{property.Name}'";
				}
			}

			return $"Remove the initializer for entity property '{property.Name}'";
		}

		private static bool IsByteArray(ITypeSymbol type)
		{
			return type is IArrayTypeSymbol arrayType &&
				arrayType.ElementType.SpecialType == SpecialType.System_Byte;
		}

		private static bool IsCollection(ITypeSymbol type)
		{
			if (type is IArrayTypeSymbol)
			{
				return true;
			}

			if (type is not INamedTypeSymbol namedType)
			{
				return false;
			}

			return namedType.AllInterfaces.Any(candidate =>
				candidate.Name == "IEnumerable" &&
				(candidate.ContainingNamespace.ToDisplayString() == "System.Collections" ||
				candidate.ContainingNamespace.ToDisplayString() == "System.Collections.Generic"));
		}

		private static bool IsNullForgiving(ExpressionSyntax initializer)
		{
			return initializer is PostfixUnaryExpressionSyntax suppression &&
				suppression.IsKind(SyntaxKind.SuppressNullableWarningExpression) &&
				suppression.Operand.IsKind(SyntaxKind.NullLiteralExpression);
		}
	}
}
