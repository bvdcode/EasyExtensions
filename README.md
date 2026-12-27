[![License](https://img.shields.io/github/license/bvdcode/EasyExtensions)](https://github.com/bvdcode/EasyExtensions/blob/main/LICENSE.md)
[![NuGet](https://img.shields.io/nuget/v/EasyExtensions.svg?label=EasyExtensions)](https://www.nuget.org/packages/EasyExtensions/)
[![NuGet downloads](https://img.shields.io/nuget/dt/EasyExtensions?color=9100ff)](https://www.nuget.org/packages/EasyExtensions/)
[![FuGet](https://img.shields.io/badge/fuget-f88445?logo=readme&logoColor=white)](https://www.fuget.org/packages/EasyExtensions)
[![Build](https://img.shields.io/github/actions/workflow/status/bvdcode/EasyExtensions/publish-release.yml?branch=main)](https://github.com/bvdcode/EasyExtensions/actions/workflows/publish-release.yml)
[![CodeFactor](https://www.codefactor.io/repository/github/bvdcode/EasyExtensions/badge)](https://www.codefactor.io/repository/github/bvdcode/EasyExtensions)
![GitHub repo size](https://img.shields.io/github/repo-size/bvdcode/EasyExtensions)

# EasyExtensions

EasyExtensions is a modular set of .NET packages for application code that tends to repeat across projects: core BCL extensions, ASP.NET Core helpers, PostgreSQL/EF Core setup, Quartz job registration, WebDAV clients, ImageSharp utilities, embedded fonts, streaming AES-GCM encryption, and a lightweight mediator.

The repository is intentionally split into small NuGet packages. Install only the package you need, keep your application dependencies narrow, and use the XML documentation in your IDE or [FuGet](https://www.fuget.org/packages/EasyExtensions) when you need a full API reference.

## Contents

- [Packages](#packages)
- [Installation](#installation)
- [Quick Examples](#quick-examples)
- [Configuration Notes](#configuration-notes)
- [Build and Test](#build-and-test)
- [Releases](#releases)
- [Contributing](#contributing)
- [License](#license)

## Packages

| Package | Target | Use when you need |
| --- | --- | --- |
| [EasyExtensions](https://www.nuget.org/packages/EasyExtensions/) | `netstandard2.1` | Core extensions and helpers for strings, hashes, streams, enums, dates, IP/networking, claims, random strings, queues, password hashing abstractions, Brotli HTTP helpers, and stream cipher abstractions. |
| [EasyExtensions.Analyzers](https://www.nuget.org/packages/EasyExtensions.Analyzers/) | Roslyn | Maintainability rules for C# projects, including a hard 400-significant-line limit for source files. |
| [EasyExtensions.AspNetCore](https://www.nuget.org/packages/EasyExtensions.AspNetCore/) | `net11.0` | ASP.NET Core helpers for exception responses, health checks, CORS, request metadata, rate limiting helpers, console logging, controllers, form files, CPU usage, and PBKDF2 password hashing registration. |
| [EasyExtensions.AspNetCore.Authorization](https://www.nuget.org/packages/EasyExtensions.AspNetCore.Authorization/) | `net11.0` | JWT authentication setup, token creation, claim building, development authorization bypass, and a base auth controller with login, refresh, logout, password, and Google login hooks. |
| [EasyExtensions.AspNetCore.Sentry](https://www.nuget.org/packages/EasyExtensions.AspNetCore.Sentry/) | `net11.0` | Sentry ASP.NET Core integration with user capture. |
| [EasyExtensions.AspNetCore.Stack](https://www.nuget.org/packages/EasyExtensions.AspNetCore.Stack/) | `net11.0` | One-call application setup for controllers, logging, compression, Quartz, SignalR, CORS, health checks, optional PostgreSQL, optional authorization, and optional EasyVault secrets. |
| [EasyExtensions.Clients](https://www.nuget.org/packages/EasyExtensions.Clients/) | `net11.0` | Cached IP lookup helpers backed by ipapi.co and configurable GeoIP endpoints. |
| [EasyExtensions.Crypto](https://www.nuget.org/packages/EasyExtensions.Crypto/) | `net11.0` | Streaming AES-GCM encryption/decryption, per-chunk authentication, HKDF subkeys, secure random bytes, and hash helpers. |
| [EasyExtensions.Drawing](https://www.nuget.org/packages/EasyExtensions.Drawing/) | `net11.0` | ImageSharp helpers for JPEG conversion, drawing text, blurred backgrounds, automatic brightness adjustment, and font integration. |
| [EasyExtensions.EntityFrameworkCore](https://www.nuget.org/packages/EasyExtensions.EntityFrameworkCore/) | `net11.0` | Audited entities and DbContext base types, Gridify mapper registration, database health checks, and migration helpers. |
| [EasyExtensions.EntityFrameworkCore.Npgsql](https://www.nuget.org/packages/EasyExtensions.EntityFrameworkCore.Npgsql/) | `net11.0` | PostgreSQL DbContext registration, connection string construction, extension metadata checks, lazy loading options, and design-time factory registration. |
| [EasyExtensions.Fonts](https://www.nuget.org/packages/EasyExtensions.Fonts/) | `netstandard2.1` | Embedded public-domain/CC0 fonts: Tuffy (Regular, Bold, Italic, Bold Italic), Y224, OSerif (Latin only), and Public Pixel. No font attribution or license notices required. |
| [EasyExtensions.Passkeys](Sources/EasyExtensions.Passkeys/README.md) | `net11.0` | WebAuthn passkey registration and authentication, existing COSE public keys, ECDSA/RSA/Ed25519 verification, and attestation policies without Fido2 or NSec. |
| [EasyExtensions.Mediator](https://www.nuget.org/packages/EasyExtensions.Mediator/) | `netstandard2.1` | A MediatR v12.5.0 based mediator package with request, notification, stream request, pipeline behavior, pre/post processor, and exception processor support. |
| [EasyExtensions.Quartz](https://www.nuget.org/packages/EasyExtensions.Quartz/) | `netstandard2.1` | Reflection-based Quartz job registration with `JobTriggerAttribute`, hosted service setup, and optional PostgreSQL persistent store. |
| [EasyExtensions.WebDav](https://www.nuget.org/packages/EasyExtensions.WebDav/) | `netstandard2.1` | WebDAV and Nextcloud file operations: folders, existence checks, uploads, listings, downloads, and deletes. |
| [EasyExtensions.Windows](https://www.nuget.org/packages/EasyExtensions.Windows/) | `netstandard2.1` | Windows-specific helpers for shortcuts and moving files or directories to the recycle bin. |

## Installation

Install packages individually:

```bash
dotnet add package EasyExtensions
dotnet add package EasyExtensions.Analyzers
dotnet add package EasyExtensions.AspNetCore
dotnet add package EasyExtensions.Crypto
dotnet add package EasyExtensions.EntityFrameworkCore.Npgsql
```

For an opinionated ASP.NET Core setup, start with:

```bash
dotnet add package EasyExtensions.AspNetCore.Stack
```

The analyzer package enables the following build errors by default. Their severity is analyzer-owned, so `dotnet_diagnostic.EEX*.severity` entries cannot lower or disable them. Use a local `#pragma warning disable EEXxxxx` only for an explicitly approved exception:

| Rule | Enforces |
| --- | --- |
| `EEX0001` | C# files stay within a hard maximum of 400 significant lines. |
| `EEX0002` | The `sealed` keyword is not used. |
| `EEX0003` | Each file contains one top-level class, record, interface, or enum, except a Mediator request with its handlers. |
| `EEX0004` | Specify delete behavior explicitly with `[DeleteBehavior(...)]` on the dependent navigation. Any defined `DeleteBehavior` value is accepted. |
| `EEX0005` | EF Core data models use data annotations. The rule allows `Entity`, `Property`, `HasConversion`, and shadow property configuration. |
| `EEX0006` | Entities rooted in `DbSet<T>`, `[Table]`, or an existing `BaseEntity<T>` graph derive from `BaseEntity<T>`, except explicit natural-key entities with `[Key]` and no conventional `Id`. |
| `EEX0007` | `*Dto` types with a non-nullable value-type `Id` derive from `BaseDto<T>`. |
| `EEX0008` | Concrete Quartz `IJob` implementations declare `JobTriggerAttribute`. |
| `EEX0009` | EF Core raw SQL, Dapper query/execute APIs, and `DbCommand.CommandText` are not used. |
| `EEX0010` | EF entity properties and fields do not end with `Utc`. |
| `EEX0011` | Reflection discovery, activation, and invocation APIs require an explicit diagnostic suppression; runtime type names and `Type.IsAssignableFrom` are allowed. |
| `EEX0012` | EF entity properties avoid business defaults: non-nullable strings, required byte arrays, and other reference values use `null!`; non-nullable collections may use `[]`; nullable properties have no initializer. |
| `EEX0013` | An enum is not duplicated by a same-named `*Dto` type. |
| `EEX0014` | Local variables use explicit types, except where the inferred type is anonymous and cannot be named, plus the existing LINQ, tuple deconstruction, and visible generic construction exceptions. |
| `EEX0015` | EF Core `ExecuteUpdate`, `ExecuteDelete`, and their async variants are prohibited, including method-group references. Modify tracked entities and use `SaveChanges` / `SaveChangesAsync` instead. |
| `EEX0016` | DbContext subclasses declare instance `DbSet<T>` properties or fields and use primary or empty-bodied instance constructors. Other members, including `OnModelCreating`, `OnConfiguring`, and `ConfigureConventions` overrides, require a local suppression. |
| `EEX0017` | Dictionary properties omit `TypeName` in `[Column]`. Use `[Column("metadata")]` to specify the column name. |
| `EEX0018` | EF entity properties stored in a column declare an explicit snake_case name with `[Column("column_name")]`. Navigation, unmapped, and computed properties without a mapping attribute are excluded. |
| `EEX0019` | Scalar JSON columns use `JsonElement` or `JsonElement?` and omit `TypeName` in `[Column]`. Npgsql infers `jsonb` from the CLR type. |
| `EEX0020` | EF entity roots declare an explicit snake_case table name with `[Table("table_name")]`. Derived and owned entities that share a table use the existing mapping. Any explicit table name on them must also be snake_case. |
| `EEX0021` | EF entity models cannot declare methods. Constructors and property accessors remain allowed. |

`EEX0015` resolves EF Core method symbols, so unrelated methods with the same names are unaffected. Tracked `Add`, `Update`, `Remove`, their range variants, and read-only `AsNoTracking` queries remain allowed. Raw SQL is covered separately by `EEX0009`.

Blank lines, comment-only lines, and generated files are excluded from `EEX0001`. The 400-line ceiling cannot be raised. `max_lines` may only set a stricter lower limit:

```ini
[*.cs]
dotnet_code_quality.EEX0001.max_lines = 300
```

The package also applies its Microsoft SDK analyzer policy transitively: `CA1849` and `IDE0160` are errors, while `IDE0290` and `IDE0041` are warnings. It enables the latest SDK analysis level and build-time code-style enforcement automatically. Consuming projects may override these defaults in their own `.editorconfig`.

## Quick Examples

### Core Helpers

```csharp
using EasyExtensions.Extensions;
using EasyExtensions.Helpers;
using System.Net;

string digest = "hello".Sha512();
IPAddress network = IPAddress.Parse("192.168.10.25").GetNetwork(24);
string maskedEmail = StringHelpers.HideEmail("vadim@example.com");
```

### Clients

```csharp
using EasyExtensions.Clients;

var defaultGeoIp = await GeoIpClient.Shared.LookupAsync("8.8.8.8");

var bridgeGeoIpClient = new GeoIpClient("https://bridge.cottoncloud.dev/api/v1/lookup");
var bridgeGeoIp = await bridgeGeoIpClient.LookupAsync("8.8.8.8");
```

### ASP.NET Core

```csharp
using EasyExtensions.AspNetCore.Extensions;

builder.Logging.AddSimpleConsoleLogging();

builder.Services
    .AddDefaultHealthChecks()
    .AddDefaultCorsWithOrigins("https://app.example.com")
    .AddExceptionHandler()
    .AddPbkdf2PasswordHashService();
```

### JWT Authorization

```csharp
using EasyExtensions.AspNetCore.Authorization.Extensions;

builder.Services.AddJwt(useCookies: true);
```

```json
{
  "JwtSettings": {
    "Key": "0123456789abcdef0123456789abcdef",
    "Issuer": "my-api",
    "Audience": "my-clients",
    "LifetimeMinutes": 60
  }
}
```

### EasyStack

```csharp
using EasyExtensions.AspNetCore.Stack.Extensions;

builder.AddEasyStack(stack => stack
    .WithPostgres<AppDbContext>(useLazyLoadingProxies: false)
    .AddAuthorization()
    .UseSecrets(useSecrets: true));
```

### PostgreSQL and EF Core

```csharp
using EasyExtensions.EntityFrameworkCore.Npgsql.Extensions;
using EasyExtensions.EntityFrameworkCore.Npgsql.Models;

builder.Services.AddPostgresDbContext<AppDbContext>(postgres =>
{
    postgres.ConfigurationSection = "DatabaseSettings";
    postgres.UseLazyLoadingProxies = false;
});

bool isInstalled = await dbContext.Database.IsExtensionInstalledAsync("vector", cancellationToken);
bool isAvailable = await dbContext.Database.IsExtensionAvailableAsync("vector", cancellationToken);

PostgresVectorIndexDefinition indexDefinition = new(
    SchemaName: "public",
    TableName: "file_embeddings",
    IndexName: "ix_file_embeddings_bge_m3_v1",
    VectorColumnName: "embedding",
    Dimensions: 1024,
    FilterColumnName: "index_version",
    FilterValue: 1);

await dbContext.Database.CreateVectorCosineHnswIndexConcurrentlyAsync(indexDefinition, cancellationToken);

PostgresIndexStatus indexStatus = await dbContext.Database.GetIndexStatusAsync(
    schemaName: indexDefinition.SchemaName,
    tableName: indexDefinition.TableName,
    indexName: indexDefinition.IndexName,
    cancellationToken: cancellationToken);

bool isReady = indexStatus.IsValid && indexStatus.IsCompatibleWith(indexDefinition);
```

Index compatibility uses catalog metadata and the supported column-cast and integer-equality
expressions. Quoted identifiers, including `quote_all_identifiers=on`, do not affect the result.
Other expressions or predicates produce a null `VectorDefinition` and are not compatible.
`Definition` contains PostgreSQL's SQL rendering for display only.

Enable strict-order HNSW iterative scans only for the transaction running the search:

```csharp
await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
await dbContext.Database.EnableHnswStrictOrderScanAsync(cancellationToken);
// Execute and materialize the search query here, before completing the transaction.
await transaction.CommitAsync(cancellationToken);
```

This executes `SET LOCAL hnsw.iterative_scan = strict_order;` and requires an active
EF Core transaction. The setting expires on commit or rollback.

```json
{
  "DatabaseSettings": {
    "Host": "localhost",
    "Port": "5432",
    "Username": "postgres",
    "Password": "postgres",
    "Database": "app"
  }
}
```

### Quartz Jobs

```csharp
using EasyExtensions.Quartz.Attributes;
using EasyExtensions.Quartz.Extensions;
using Quartz;

[JobTrigger(minutes: 5, startNow: true)]
public class CleanupJob : IJob
{
    public Task Execute(IJobExecutionContext context)
    {
        return Task.CompletedTask;
    }
}

builder.Services.AddQuartzJobs();
```

### Streaming Encryption

```csharp
using EasyExtensions.Crypto;
using System.Security.Cryptography;

byte[] masterKey = RandomNumberGenerator.GetBytes(AesGcmStreamCipher.KeySize);
using var cipher = new AesGcmStreamCipher(masterKey, memoryLimitBytes: 256L * 1024 * 1024);

await using var input = File.OpenRead("plain.bin");
await using var encrypted = File.Create("plain.bin.eegcm");
await cipher.EncryptAsync(input, encrypted);

await using var cipherText = File.OpenRead("plain.bin.eegcm");
await using var plainText = File.Create("plain-restored.bin");
await cipher.DecryptAsync(cipherText, plainText);
```

### WebDAV and Nextcloud

```csharp
using EasyExtensions.WebDav;

using var client = WebDavCloudClient.CreateNextcloudClient(
    "https://cloud.example.com",
    username: "user",
    password: "app-password");

await client.CreateFolderAsync("backups");
using var backup = File.OpenRead("backup.zip");
await client.UploadFileAsync(backup, "backups/backup.zip");
```

## Configuration Notes

- The full solution currently uses the .NET 11 SDK. Some packages still target `netstandard2.1`; see the package table before choosing a package for older applications.
- `EasyExtensions.AspNetCore.Authorization` accepts either a `JwtSettings` section or flat `JwtKey`, `JwtIssuer`, `JwtAudience`, and `JwtLifetimeMinutes` keys. Configure a persistent signing key in production.
- `EasyExtensions.AspNetCore.Stack` allows all CORS origins when `CorsOrigins` is missing. Set `CorsOrigins` explicitly for production services.
- `EasyExtensions.AspNetCore.Sentry` enables `SendDefaultPii` when Sentry is active. Review this against your data handling policy.
- `EasyExtensions.Crypto` expects you to own key storage and rotation. Do not hard-code master keys in source control.
- `EasyExtensions.WebDav` currently changes `ServicePointManager.ServerCertificateValidationCallback`; review this before production use.

## Build and Test

For Release builds of the drawing package or the full solution, set the
`SixLaborsLicenseKey` environment variable to a valid SixLabors license.
GitHub Actions reads it from the `SIXLABORS_LICENSE_KEY` repository secret.

```bash
git clone https://github.com/bvdcode/EasyExtensions.git
cd EasyExtensions/Sources
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

The solution requires the .NET 11 SDK. The test projects use NUnit and target `net11.0`.

## Releases

Version 4 targets .NET 11 for packages that previously required .NET 10. Packages targeting .NET Standard retain their existing target frameworks.

The Entity Framework packages use stable EF Core 11 and the Npgsql 11 provider.

GitHub Actions builds and tests pushes and pull requests targeting `main` or `develop`. Pushes to `main` also calculate the release version, pack NuGet packages, publish them to GitHub Packages and NuGet.org, and create a GitHub release. Versioning is driven by GitVersion; the current `next-version` is configured in [GitVersion.yml](GitVersion.yml).

## Contributing

Contributions are welcome. For a clean pull request:

1. Fork the repository.
2. Create a focused feature branch.
3. Add or update tests for behavior changes.
4. Run `dotnet test` from `Sources/`.
5. Update this README when package scope, setup, or public examples change.
6. Open a pull request with a clear description of the change.

Issues and feature requests are also welcome. Small, well-scoped proposals are easiest to review.

## License

Most packages are distributed under the MIT License. See [LICENSE.md](LICENSE.md).

`EasyExtensions.Mediator` is based on MediatR v12.5.0 and uses Apache-2.0 package licensing. See [Sources/EasyExtensions.Mediator/LICENSE.md](Sources/EasyExtensions.Mediator/LICENSE.md).

## Contact

Created and maintained by [Vadim Belov](mailto:github-easy-extensions@belov.us).
