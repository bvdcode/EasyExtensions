using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace EasyExtensions.Analyzers.Tests
{
	public class EntityColumnAnalyzerTests
	{
		private const string RemoveTypeNameFix = "Remove TypeName from [Column] on JsonElement property 'Details'";
		private const string ChangePropertyTypeFix = "Use JsonElement or JsonElement? for property 'Details'";

		[Test]
		public async Task MissingOrInvalidColumnNames_AreReportedOnlyForMappedProperties()
		{
			const string source = """
				using System.Collections.Generic;
				using System.ComponentModel.DataAnnotations.Schema;
				using Microsoft.EntityFrameworkCore;

				public class AppContext : DbContext
				{
					public DbSet<Order> Orders => Set<Order>();
				}

				public class Order : OrderBase
				{
					[Column("buyer_id")]
					public int BuyerId { get; private set; }
					public Buyer Buyer { get; set; } = null!;
					[Column("OrderTotal")]
					public decimal Total { get; set; }
					[Column(TypeName = "numeric")]
					public decimal Tax { get; set; }
					[NotMapped]
					public string DisplayName { get; set; } = "";
					public string DisplayTotal => Total.ToString();
					public static int Counter { get; set; }
				}

				public class OrderBase
				{
					public int Id { get; protected set; }
				}

				public class Buyer
				{
					[Column("id")]
					public int Id { get; set; }
					public ICollection<Order> Orders { get; set; } = [];
				}

				public class OrderDto
				{
					public decimal Total { get; set; }
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new EntityColumnAnalyzer());

			Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.All.EqualTo("EEX0018"));
			Assert.That(diagnostics.Select(diagnostic =>
				source.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length)),
				Is.EquivalentTo(new[] { "Total", "Tax", "Id" }));
		}

		[TestCase("JsonElement?", "")]
		[TestCase("JsonElement", "")]
		[TestCase("Dictionary<string, string>?", "")]
		[TestCase("string", ", TypeName = \"citext\"")]
		public async Task SupportedColumnMappings_Pass(string propertyType, string columnType)
		{
			ImmutableArray<Diagnostic> diagnostics = await AnalyzeColumnAsync(propertyType, columnType);

			Assert.That(diagnostics, Is.Empty);
		}

		[TestCase("string", ", TypeName = \"jsonb\"", ChangePropertyTypeFix + " and remove TypeName from [Column]")]
		[TestCase("JsonElement", ", TypeName = \"jsonb\"", RemoveTypeNameFix)]
		[TestCase("JsonElement?", ", TypeName = \"json\"", RemoveTypeNameFix)]
		[TestCase("JsonElement", ", TypeName = \"text\"", RemoveTypeNameFix)]
		[TestCase("JsonElement?", ", TypeName = null", RemoveTypeNameFix)]
		[TestCase("JsonDocument?", "", ChangePropertyTypeFix)]
		public async Task UnsupportedJsonColumnMappings_ReportTheRequiredFix(string propertyType, string columnType, string expectedFix)
		{
			ImmutableArray<Diagnostic> diagnostics = await AnalyzeColumnAsync(propertyType, columnType);

			Assert.That(diagnostics, Has.Length.EqualTo(1));
			Assert.That(diagnostics[0].Id, Is.EqualTo("EEX0019"));
			Assert.That(diagnostics[0].GetMessage(), Is.EqualTo(expectedFix + ". Npgsql maps JsonElement to jsonb by default."));
		}

		private static Task<ImmutableArray<Diagnostic>> AnalyzeColumnAsync(string propertyType, string columnType)
		{
			string source = $$"""
				using System.Collections.Generic;
				using System.ComponentModel.DataAnnotations.Schema;
				using System.Text.Json;

				[Table("orders")]
				public class Order
				{
					[Column("details"{{columnType}})]
					public {{propertyType}} Details { get; set; }
				}
				""";

			return AnalyzerTestRunner.GetDiagnosticsAsync(source, analyzer: new EntityColumnAnalyzer());
		}
	}
}
