using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EasyExtensions.Analyzers
{
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class EntityTableNameAnalyzer : DiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
			[DiagnosticDescriptors.EntityTableName];

		public override void Initialize(AnalysisContext context)
		{
			context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
			context.EnableConcurrentExecution();
			context.RegisterCompilationAction(AnalyzeCompilation);
		}

		private static void AnalyzeCompilation(CompilationAnalysisContext context)
		{
			HashSet<INamedTypeSymbol> entities = EntityModel.DiscoverEntityTypes(
				context.Compilation, includeUnregisteredBaseTypes: false);

			foreach (INamedTypeSymbol entity in entities)
			{
				context.CancellationToken.ThrowIfCancellationRequested();
				Location? location = SymbolHelpers.GetSourceLocation(entity);
				if (location is null || entity.TypeKind != TypeKind.Class ||
					EntityModel.IsNotMapped(entity) || EntityModel.HasComplexTypeAttribute(entity))
				{
					continue;
				}

				AttributeData? table = EntityModel.GetTableAttribute(entity);
				if (table is null && (HasMappedBaseType(entity, entities) ||
					SymbolHelpers.GetAttribute(entity, "Microsoft.EntityFrameworkCore", "OwnedAttribute") is not null))
				{
					continue;
				}

				if (!EntityModel.HasSnakeCaseName(table))
				{
					context.ReportDiagnostic(Diagnostic.Create(
						DiagnosticDescriptors.EntityTableName, location, entity.Name));
				}
			}
		}

		private static bool HasMappedBaseType(INamedTypeSymbol entity, ISet<INamedTypeSymbol> entities)
		{
			for (INamedTypeSymbol? baseType = entity.BaseType; baseType is not null; baseType = baseType.BaseType)
			{
				if (entities.Contains(baseType) && !EntityModel.IsNotMapped(baseType))
				{
					return true;
				}
			}

			return false;
		}
	}
}
