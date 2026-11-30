using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace EasyExtensions.Analyzers.Tests
{
	public class DictionaryColumnTypeAnalyzerTests
	{
		[TestCase("Dictionary<string, string>?")]
		[TestCase("IDictionary<string, string>")]
		[TestCase("IReadOnlyDictionary<string, string>?")]
		[TestCase("System.Collections.IDictionary")]
		[TestCase("SortedDictionary<string, string>")]
		public async Task ExplicitColumnType_IsRejected(string propertyType)
		{
			string source = $$"""
				using System.Collections.Generic;
				using Column = System.ComponentModel.DataAnnotations.Schema.ColumnAttribute;

				public class Customer
				{
					[Column("preferences", TypeName = "jsonb")]
					public {{propertyType}} Preferences { get; set; }
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new DictionaryColumnTypeAnalyzer());

			Assert.That(diagnostics, Has.Length.EqualTo(1));
			Assert.That(diagnostics[0].Id, Is.EqualTo("EEX0017"));
			Assert.That(source.Substring(diagnostics[0].Location.SourceSpan.Start, diagnostics[0].Location.SourceSpan.Length),
				Is.EqualTo("TypeName = \"jsonb\""));
		}

		[Test]
		public async Task ProviderMappingAndExplicitTypesForOtherProperties_AreAllowed()
		{
			const string source = """
				using System.Collections.Generic;
				using System.ComponentModel.DataAnnotations.Schema;
				using System.Text.Json;

				public class Customer
				{
					[Column("preferences")]
					public Dictionary<string, string>? Preferences { get; set; }

					public Dictionary<string, string>? Metadata { get; set; }

					[Column("recurrence", TypeName = "jsonb")]
					public JsonElement? Recurrence { get; set; }
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new DictionaryColumnTypeAnalyzer());

			Assert.That(diagnostics, Is.Empty);
		}
	}
}
