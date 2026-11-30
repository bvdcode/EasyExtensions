using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EasyExtensions.Analyzers
{
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class EntityColumnAnalyzer : DiagnosticAnalyzer
	{
		private static readonly Regex SnakeCase = new(@"\A[a-z][a-z0-9]*(?:_[a-z0-9]+)*\z", RegexOptions.CultureInvariant);

		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
			[DiagnosticDescriptors.EntityColumnName, DiagnosticDescriptors.EntityJsonColumn];

		public override void Initialize(AnalysisContext context)
		{
			context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution();
			context.RegisterCompilationAction(AnalyzeCompilation);
		}

		private static void AnalyzeCompilation(CompilationAnalysisContext context)
		{
			HashSet<INamedTypeSymbol> entities = EntityModel.DiscoverEntityTypes(context.Compilation);
			foreach (INamedTypeSymbol entity in entities)
			{
				foreach (IPropertySymbol property in entity.GetMembers().OfType<IPropertySymbol>())
				{
					context.CancellationToken.ThrowIfCancellationRequested();
					AnalyzeProperty(context, property, entities);
				}
			}
		}

		private static void AnalyzeProperty(
			CompilationAnalysisContext context,
			IPropertySymbol property,
			ISet<INamedTypeSymbol> entities)
		{
			Location? location = property.Locations.FirstOrDefault(candidate => candidate.IsInSource);
			if (location is null || property.IsStatic || property.IsIndexer || EntityModel.IsNotMapped(property))
			{
				return;
			}

			AttributeData? column = EntityModel.GetColumnAttribute(property);
			if (column is null &&
				(property.GetMethod?.DeclaredAccessibility != Accessibility.Public ||
					property.SetMethod is null ||
					EntityModel.TryGetNavigationTarget(property.Type, entities, out _, out _) ||
					(property.Type is INamedTypeSymbol type && EntityModel.HasComplexTypeAttribute(type))))
			{
				return;
			}

			if (column?.ConstructorArguments.FirstOrDefault().Value is not string columnName ||
				!SnakeCase.IsMatch(columnName))
			{
				context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.EntityColumnName, location, property.Name));
			}

			string? jsonMappingFix = GetJsonMappingFix(property, column);
			if (jsonMappingFix is not null)
			{
				context.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.EntityJsonColumn, location, jsonMappingFix));
			}
		}

		private static string? GetJsonMappingFix(IPropertySymbol property, AttributeData? column)
		{
			KeyValuePair<string, TypedConstant> typeName = column?.NamedArguments.FirstOrDefault(
				argument => argument.Key == "TypeName") ?? default;
			bool hasExplicitType = typeName.Key is not null;
			INamedTypeSymbol? type = SymbolHelpers.UnwrapNullableValueType(property.Type) as INamedTypeSymbol;

			if (type is not null && SymbolHelpers.Matches(type, "System.Text.Json", "JsonElement", 0))
			{
				return hasExplicitType ? $"Remove TypeName from [Column] on JsonElement property '{property.Name}'" : null;
			}

			string? storeType = (typeName.Value.Value as string)?.Trim();
			bool isJsonStoreType = string.Equals(storeType, "json", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(storeType, "jsonb", StringComparison.OrdinalIgnoreCase);
			bool isJsonDocument = type is not null && SymbolHelpers.Matches(type, "System.Text.Json", "JsonDocument", 0);
			bool hasUnsupportedJsonType = isJsonStoreType &&
				(type is null || !DictionaryColumnTypeAnalyzer.IsDictionary(property.Type));
			if (!isJsonDocument && !hasUnsupportedJsonType)
			{
				return null;
			}

			string changePropertyType = $"Use JsonElement or JsonElement? for property '{property.Name}'";
			return hasExplicitType ? changePropertyType + " and remove TypeName from [Column]" : changePropertyType;
		}
	}
}
