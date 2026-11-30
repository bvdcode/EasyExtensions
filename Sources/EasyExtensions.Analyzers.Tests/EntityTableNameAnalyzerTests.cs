using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using NUnit.Framework;

namespace EasyExtensions.Analyzers.Tests
{
	public class EntityTableNameAnalyzerTests
	{
		[TestCase("", false)]
		[TestCase("[Table(\"TaskItems\")]", false)]
		[TestCase("[Table(\"task__items\")]", false)]
		[TestCase("[Table(\"\")]", false)]
		[TestCase("[Table(\"task_items_v2\", Schema = \"app\")]", true)]
		public async Task TableNameMustBeExplicitSnakeCase(string attribute, bool allowed)
		{
			string source = $$"""
				using System.ComponentModel.DataAnnotations.Schema;
				using Microsoft.EntityFrameworkCore;

				public class AppContext : DbContext
				{
					public DbSet<TaskItem> Tasks => Set<TaskItem>();
				}

				{{attribute}}
				public class TaskItem
				{
					public int Id { get; set; }
				}
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new EntityTableNameAnalyzer());

			if (allowed)
			{
				Assert.That(diagnostics, Is.Empty);
				return;
			}

			Assert.That(diagnostics, Has.Length.EqualTo(1));
			Assert.That(diagnostics[0].Id, Is.EqualTo("EEX0020"));
			Assert.That(diagnostics[0].GetMessage(), Does.Contain("[Table(\"table_name\")]"));
		}

		[Test]
		public async Task MappedHierarchy_RequiresTableNameOnRootAndChecksExplicitDerivedNames()
		{
			const string source = """
				using EasyExtensions.EntityFrameworkCore.Abstractions;
				using Microsoft.EntityFrameworkCore;
				using System;
				using System.ComponentModel.DataAnnotations.Schema;

				public class AppContext : DbContext
				{
					public DbSet<Event> Events => Set<Event>();
					public DbSet<SharedEvent> SharedEvents => Set<SharedEvent>();
				}

				public abstract class CommonEntity : BaseEntity<Guid>;
				public abstract class Event : CommonEntity;
				public class SharedEvent : Event;

				[Table("NamedEvents")]
				public class NamedEvent : Event;

				[NotMapped]
				public class UnmappedEntity : CommonEntity;

				[Owned]
				public class OwnedEntity : CommonEntity;
				""";

			ImmutableArray<Diagnostic> diagnostics = await AnalyzerTestRunner.GetDiagnosticsAsync(
				source, analyzer: new EntityTableNameAnalyzer());

			Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.All.EqualTo("EEX0020"));
			Assert.That(diagnostics.Select(diagnostic =>
				source.Substring(diagnostic.Location.SourceSpan.Start, diagnostic.Location.SourceSpan.Length)),
				Is.EquivalentTo(new[] { "Event", "NamedEvent" }));
		}
	}
}
