using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace EasyExtensions.Analyzers.Tests
{
	public class EntityMethodAnalyzerTests
	{
		[Test]
		public async Task EntityMethods_AreRejected_WhileConstructorsAndPropertiesAreAllowed()
		{
			const string source = """
				using System.ComponentModel.DataAnnotations.Schema;
				using Microsoft.EntityFrameworkCore;

				public class AppContext : DbContext
				{
					public DbSet<Order> Orders => Set<Order>();
					public void Configure() { }
				}

				[Table("orders")]
				public class Order
				{
					public Order() { }
					public int Id { get; set; }
					public string Name { get; set; } = null!;
					public string DisplayName => Name;
					public string GetDisplayName() => DisplayName;
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new EntityMethodAnalyzer());

			Assert.That(diagnostics, Has.Length.EqualTo(1));
			Assert.That(diagnostics[0].Id, Is.EqualTo("EEX0021"));
			Assert.That(diagnostics[0].GetMessage(), Is.EqualTo(
				"Remove method 'GetDisplayName' from entity model 'Order'"));
			Assert.That(diagnostics.Select(diagnostic =>
				source.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length)),
				Is.EqualTo(new[] { "GetDisplayName" }));
		}

		[Test]
		public async Task InterfaceMethodsAndOperators_AreRejected()
		{
			const string source = """
				using System.ComponentModel.DataAnnotations.Schema;

				public interface IOrderCode
				{
					string GetCode();
				}

				[Table("orders")]
				public class Order : IOrderCode
				{
					public int Id { get; set; }
					string IOrderCode.GetCode() => Id.ToString();
					public static Order operator +(Order left, Order right) => left;
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new EntityMethodAnalyzer());

			Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.All.EqualTo("EEX0021"));
			Assert.That(diagnostics.Select(diagnostic => diagnostic.GetMessage()), Is.EquivalentTo(new[]
			{
				"Remove method 'IOrderCode.GetCode' from entity model 'Order'",
				"Remove method 'op_Addition' from entity model 'Order'"
			}));
		}

		[Test]
		public async Task UnmappedAndComplexTypes_AreIgnored()
		{
			const string source = """
				using System.ComponentModel.DataAnnotations.Schema;
				using Microsoft.EntityFrameworkCore;

				public class AppContext : DbContext
				{
					public DbSet<Order> Orders => Set<Order>();
				}

				[NotMapped]
				public class UnmappedOrder
				{
					public void Configure() { }
				}

				[ComplexType]
				public class OrderDetails
				{
					public void Configure() { }
				}

				[Table("orders")]
				public class Order
				{
					public int Id { get; set; }
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new EntityMethodAnalyzer());

			Assert.That(diagnostics, Is.Empty);
		}
	}
}
