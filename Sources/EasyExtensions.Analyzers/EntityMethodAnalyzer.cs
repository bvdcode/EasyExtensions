using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EasyExtensions.Analyzers
{
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class EntityMethodAnalyzer : DiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
			[DiagnosticDescriptors.EntityMethod];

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
				if (EntityModel.IsNotMapped(entity) || EntityModel.HasComplexTypeAttribute(entity))
				{
					continue;
				}

				foreach (IMethodSymbol method in entity.GetMembers().OfType<IMethodSymbol>())
				{
					if (IsAllowedMethod(method))
					{
						continue;
					}

					Location? location = method.Locations.FirstOrDefault(candidate => candidate.IsInSource);
					if (location is null)
					{
						continue;
					}

					context.ReportDiagnostic(Diagnostic.Create(
						DiagnosticDescriptors.EntityMethod,
						location,
						method.Name,
						entity.Name));
				}
			}
		}

		private static bool IsAllowedMethod(IMethodSymbol method)
		{
			return method.IsImplicitlyDeclared ||
				method.MethodKind is MethodKind.Constructor or
					MethodKind.StaticConstructor or
					MethodKind.PropertyGet or
					MethodKind.PropertySet or
					MethodKind.EventAdd or
					MethodKind.EventRemove;
		}
	}
}
