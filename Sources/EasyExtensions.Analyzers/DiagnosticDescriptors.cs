using Microsoft.CodeAnalysis;

namespace EasyExtensions.Analyzers
{
	internal static class DiagnosticDescriptors
	{
		private static readonly string[] EnforcedSeverityTags =
			[WellKnownDiagnosticTags.CustomSeverityConfigurable];
		private static readonly string[] CompilationEndEnforcedSeverityTags =
			[WellKnownDiagnosticTags.CompilationEnd, WellKnownDiagnosticTags.CustomSeverityConfigurable];

		public static readonly DiagnosticDescriptor FileTooLong = new(
			DiagnosticIds.FileTooLong,
			"Source file is too long",
			"Source file contains {0} code lines, exceeding the maximum of {1}",
			"Maintainability",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Large source files tend to accumulate multiple responsibilities and become harder to navigate, understand, and maintain.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor SealedKeyword = new(
			DiagnosticIds.SealedKeyword,
			"Do not use the sealed keyword",
			"Remove the sealed keyword",
			"Design",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Types and members must remain extensible unless the rule is explicitly suppressed.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor MultipleTopLevelTypes = new(
			DiagnosticIds.MultipleTopLevelTypes,
			"Keep one top-level type per file",
			"Split the {0} top-level type declarations into separate files",
			"Maintainability",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Classes, records, interfaces, and enums should be stored in separate files. A mediator request and its handlers may share a file.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor ExplicitDeleteBehavior = new(
			DiagnosticIds.ExplicitDeleteBehavior,
			"Specify relationship delete behavior explicitly",
			"Choose a DeleteBehavior value in [DeleteBehavior(...)] on the dependent navigation for '{0}'",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Specify what happens to dependent entities when the principal is deleted. The rule accepts any defined DeleteBehavior value.",
			customTags: CompilationEndEnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EfFluentModelConfiguration = new(
			DiagnosticIds.EfFluentModelConfiguration,
			"Do not configure the EF model with Fluent API",
			"Fluent API call '{0}' configures the EF model. Use a data annotation where supported.",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Use data annotations for EF Core model configuration. The rule allows Entity, Property, HasConversion, and shadow property configuration.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityBaseType = new(
			DiagnosticIds.EntityBaseType,
			"Entity must derive from BaseEntity<T>",
			"Entity '{0}' must derive from EasyExtensions.EntityFrameworkCore.Abstractions.BaseEntity<T>",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Entities discovered through DbSet<T>, [Table], or the entity navigation graph must derive from BaseEntity<T>. Entities with an explicit [Key] and no conventional Id are exempt.",
			customTags: CompilationEndEnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityDtoBaseType = new(
			DiagnosticIds.EntityDtoBaseType,
			"Entity DTO must derive from BaseDto<T>",
			"Entity DTO '{0}' must derive from EasyExtensions.Models.Dto.BaseDto<T>",
			"Design",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Concrete classes ending in Dto that declare a non-nullable value-type Id must derive from BaseDto<T>.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor QuartzJobTrigger = new(
			DiagnosticIds.QuartzJobTrigger,
			"Quartz job must declare JobTrigger",
			"Quartz job '{0}' must declare EasyExtensions.Quartz.Attributes.JobTriggerAttribute",
			"Usage",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Concrete Quartz jobs must declare their schedule through JobTriggerAttribute.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor RawSql = new(
			DiagnosticIds.RawSql,
			"Do not use raw SQL",
			"Raw SQL API '{0}' is prohibited. Use EF Core queries and tracked entity changes for database access.",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Database access must use Entity Framework Core modeled queries rather than raw SQL or command text.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityMemberUtcSuffix = new(
			DiagnosticIds.EntityMemberUtcSuffix,
			"Do not suffix entity members with Utc",
			"Remove the 'Utc' suffix from entity member '{0}'",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Entity timestamps are assumed to use the application's UTC convention and should not encode it in member names.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor Reflection = new(
			DiagnosticIds.Reflection,
			"Reflection requires an approved exception",
			"Reflection API '{0}' requires an approved local suppression",
			"Usage",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Reflection discovery, activation, and invocation APIs may only be used when the diagnostic is explicitly suppressed for an approved use.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityPropertyInitializer = new(
			DiagnosticIds.EntityPropertyInitializer,
			"Use a supported entity property initializer",
			"{0}",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Leave nullable properties and scalar value types without an initializer. For non-nullable collections, use [] if an initializer is needed. For byte arrays and other non-nullable references, use null! if needed.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EnumDto = new(
			DiagnosticIds.EnumDto,
			"Do not create DTOs for enums",
			"Use enum '{1}' directly in place of DTO '{0}'",
			"Design",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "An enum should be used directly in API models and database entities instead of being wrapped in a same-named DTO.",
			customTags: CompilationEndEnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EfUntrackedMutation = new(
			DiagnosticIds.EfUntrackedMutation,
			"Do not bypass the EF Core change tracker when modifying data",
			"EF Core API '{0}' bypasses the change tracker. Modify tracked entities and call SaveChanges or SaveChangesAsync.",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "ExecuteUpdate, ExecuteDelete, and their asynchronous variants modify database rows without change tracking or the SaveChanges pipeline.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor ExplicitLocalVariableType = new(
			DiagnosticIds.ExplicitLocalVariableType,
			"Use an explicit local variable type",
			"Replace 'var' with the explicit local variable type",
			"Style",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Use explicit local variable types except for LINQ, anonymous types, tuple deconstruction, and generic object construction with a visible type. Anonymous foreach and out variables are also allowed.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor DbContextMember = new(
			DiagnosticIds.DbContextMember,
			"Keep DbContext declarations limited to DbSets",
			"Declare only instance DbSet<T> properties or fields and primary or empty instance constructors in a DbContext",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Additional members of DbContext subclasses, including EF lifecycle overrides, require an explicit local suppression.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor DictionaryColumnType = new(
			DiagnosticIds.DictionaryColumnType,
			"Do not specify a column type for a dictionary property",
			"Remove TypeName from [Column] on dictionary property '{0}'. The EF Core provider infers the column type.",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Leave the column type of a dictionary property to the EF Core provider.",
			customTags: EnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityColumnName = new(
			DiagnosticIds.EntityColumnName,
			"Specify a snake_case column name",
			"Give property '{0}' a snake_case column name such as [Column(\"column_name\")]",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Properties persisted in EF Core columns must declare their column names in snake_case.",
			customTags: CompilationEndEnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityJsonColumn = new(
			DiagnosticIds.EntityJsonColumn,
			"Let Npgsql map JSON columns from JsonElement",
			"{0}. Npgsql maps JsonElement to jsonb by default.",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Npgsql maps JsonElement to jsonb by convention. Omit the explicit store type for scalar JSON columns.",
			customTags: CompilationEndEnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityTableName = new(
			DiagnosticIds.EntityTableName,
			"Specify a snake_case table name",
			"Give entity '{0}' a snake_case table name such as [Table(\"table_name\")]",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "Specify the table name on the root entity of a mapped hierarchy. Any explicit table name on a derived or owned entity must also be snake_case.",
			customTags: CompilationEndEnforcedSeverityTags);

		public static readonly DiagnosticDescriptor EntityMethod = new(
			DiagnosticIds.EntityMethod,
			"Do not declare methods in EF entities",
			"Remove method '{0}' from entity model '{1}'",
			"EntityFrameworkCore",
			DiagnosticSeverity.Error,
			isEnabledByDefault: true,
			description: "EF entity models may contain mapped properties and constructors, but they must not declare methods.",
			customTags: EnforcedSeverityTags);
	}
}
