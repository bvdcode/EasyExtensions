using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EasyExtensions.Analyzers
{
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class DictionaryColumnTypeAnalyzer : DiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
			[DiagnosticDescriptors.DictionaryColumnType];

		public override void Initialize(AnalysisContext context)
		{
			context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution();
			context.RegisterSymbolAction(AnalyzeProperty, SymbolKind.Property);
		}

		private static void AnalyzeProperty(SymbolAnalysisContext context)
		{
			IPropertySymbol property = (IPropertySymbol)context.Symbol;
			AttributeData? column = SymbolHelpers.GetAttribute(
				property, "System.ComponentModel.DataAnnotations.Schema", "ColumnAttribute");
			if (column?.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken) is not AttributeSyntax attribute)
			{
				return;
			}

			AttributeArgumentSyntax? typeArgument = attribute.ArgumentList?.Arguments.FirstOrDefault(
				argument => argument.NameEquals?.Name.Identifier.ValueText == "TypeName");
			if (typeArgument is null || !IsDictionary(property.Type))
			{
				return;
			}

			context.ReportDiagnostic(Diagnostic.Create(
				DiagnosticDescriptors.DictionaryColumnType,
				typeArgument.GetLocation(),
				property.Name));
		}

		private static bool IsDictionary(ITypeSymbol type)
		{
			if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullableType)
			{
				type = nullableType.TypeArguments[0];
			}

			return (type is INamedTypeSymbol namedType && IsDictionaryInterface(namedType)) ||
				type.AllInterfaces.Any(IsDictionaryInterface);
		}

		private static bool IsDictionaryInterface(INamedTypeSymbol type)
		{
			return SymbolHelpers.Matches(type, "System.Collections.Generic", "IDictionary", 2) ||
				SymbolHelpers.Matches(type, "System.Collections.Generic", "IReadOnlyDictionary", 2) ||
				SymbolHelpers.Matches(type, "System.Collections", "IDictionary", 0);
		}
	}
}
