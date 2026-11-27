using System;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace EasyExtensions.Analyzers.Tests
{
	public class DbContextMemberAnalyzerTests
	{
		[Test]
		public async Task DbSetsAndOptionsConstructors_AreAllowed()
		{
			const string source = """
				using Microsoft.EntityFrameworkCore;

				public class Customer;

				public class AppContext(DbContextOptions<AppContext> options) : DbContext(options)
				{
					public DbSet<Customer> Customers => Set<Customer>();
					private DbSet<Customer>? customers;
				}

				public class OtherContext : AppContext
				{
					public OtherContext(DbContextOptions<AppContext> options) : base(options) { }
					public DbSet<Customer> OtherCustomers { get; set; } = null!;
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new DbContextMemberAnalyzer());

			Assert.That(diagnostics, Is.Empty);
		}

		[TestCase("protected override void OnModelCreating(ModelBuilder builder) => base.OnModelCreating(builder);")]
		[TestCase("protected override void OnConfiguring(DbContextOptionsBuilder builder) { }")]
		[TestCase("protected override void ConfigureConventions(ModelConfigurationBuilder builder) { }")]
		[TestCase("private void Configure() { }")]
		[TestCase("public static DbSet<Customer>? StaticSet { get; set; }")]
		[TestCase("public DbSet<Customer> this[int index] => Set<Customer>();")]
		[TestCase("public bool IsReadOnly { get; }")]
		[TestCase("private bool isReadOnly;")]
		[TestCase("public event System.Action? Refreshed;")]
		[TestCase("private class Nested;")]
		[TestCase("static AppContext() { }")]
		[TestCase("public AppContext() { System.GC.KeepAlive(this); }")]
		public async Task ExtraMemberInDerivedPartialContext_IsRejected(string member)
		{
			string source = $$"""
				using Microsoft.EntityFrameworkCore;

				public class Customer;
				public abstract class AuditContext : DbContext;
				public partial class AppContext : AuditContext;
				public partial class AppContext
				{
					{{member}}
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new DbContextMemberAnalyzer());

			Assert.That(diagnostics, Has.Length.EqualTo(1));
			Assert.That(diagnostics[0].Id, Is.EqualTo("EEX0016"));
		}

		[Test]
		public async Task LocalPragma_AllowsOnlyTheMarkedMember()
		{
			const string source = """
				using Microsoft.EntityFrameworkCore;

				public class AppContext : DbContext
				{
				#pragma warning disable EEX0016
					protected override void OnModelCreating(ModelBuilder builder) { }
				#pragma warning restore EEX0016
					private void Configure() { }
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new DbContextMemberAnalyzer());

			Assert.That(diagnostics, Has.Length.EqualTo(1));
			Assert.That(diagnostics[0].Location.SourceSpan.Start,
				Is.EqualTo(source.IndexOf("private void", StringComparison.Ordinal)));
		}
	}
}
