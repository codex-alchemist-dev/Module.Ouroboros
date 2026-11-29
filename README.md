# Module.Ouroboros

Release version logic, update decisions and package verification contracts for staged, signed releases.

## What is in this library

- `UpdateVersion`: SemVer parsing and precedence. Build metadata (a commit hash) never changes precedence. A release outranks its own pre-release.
- `UpdateDecision`: decides whether an offered release should be taken. It refuses releases that are not newer, versions it cannot parse, and package URLs that are neither HTTPS nor loopback HTTP. Every refusal is explicit.
- `ReleaseChannel`: the four decided channels (stable, beta, nightly, LTS) with setting-value parsing.
- `UpdateManifest`: one release as an update feed describes it (version, package URL, SHA-256, signature).
- `UpdateVerifier` and `IUpdateSignatureVerifier`: checks a downloaded package against its manifest. The SHA-256 must match before the signature is tried. Everything fails closed.

## What is not in this library

Providers stay in the consuming program, so this library has no network, installer or key-store code and no third-party packages:

- feed fetchers (HTTP clients that read a feed and download packages),
- installers and restart logic,
- signature verifier implementations (certificate, OpenPGP, hardware-backed keys).

Each consumer supplies its own provider and maps it onto `IUpdateSignatureVerifier` and the manifest types.

## Usage

Parse, compare and decide:

```csharp
using Cdax.Ouroboros;

var installed = UpdateVersion.Parse("1.2.0");
var offered = UpdateVersion.Parse("1.3.0+a1b2c3d");

bool newer = offered > installed; // true; build metadata never changes precedence

var manifest = new UpdateManifest(
    Version: "1.3.0+a1b2c3d",
    PackageUrl: new Uri("https://updates.example.invalid/pkg-1.3.0.zip"),
    Sha256Hex: "<64 hex characters>",
    Signature: signatureBytes);
UpdateDecision decision = UpdateDecision.Decide(installed, manifest);
// decision.Apply is true only for a newer, parseable version at an HTTPS or loopback HTTP address.
```

Let an operator-chosen channel and a maintenance window gate an update:

```csharp
var channel = ReleaseChannels.TryParse("beta", out var parsed) ? parsed : ReleaseChannels.Default;

IMaintenanceWindow window = AlwaysOpenMaintenanceWindow.Instance; // hosts may supply their own
bool mayStart = window.IsOpen(DateTimeOffset.UtcNow);
```

Accept a client that is a few releases behind. The caller counts the releases from its feed, and the limit comes from an operator setting:

```csharp
var policy = new VersionSkewPolicy(MaxReleasesBehind: 3);
bool accepted = policy.Accepts(releasesBehind: 2); // true
```

Record an update:

```csharp
var record = new UpdateAuditRecord("MyModule", installed, offered, DateTimeOffset.UtcNow);
```

## Open items

- `IUpdateEntitlement` (a fail-open licence hook for Resibo) is not included. Its design question is still open (doc 84, question 5), so it waits for the owner.
- The version-skew limit has no built-in value. Each operator sets it.

## Status

Early extraction. The code moved from a consumer and keeps its behaviour, with two changes:

- The default `UpdateVersion` (`0.0.0`) no longer throws when compared, because its pre-release text is now read as empty.
- Comments and namespaces no longer name any product, so the library is usable in any .NET project.

Open items, decided by the owner and not by this library:

- The release channel names: LTSC, Alpha and Latest-Commit are OPEN in doc 49 section 12. The library follows the decided set (stable, beta, nightly, LTS) and has no version-matching rule for channels yet.
- Dependency on `Cdax.Core`. The library has no dependency on it yet and will take one when `Cdax.Core` lands.
- Licence: AGPL-3.0-only, the same as Bazaar (owner decision, 2026-11-29).

## Build and test

```
dotnet build Module.Ouroboros.slnx -c Release
dotnet run --project tests/Module.Ouroboros.Tests -c Release
dotnet format Module.Ouroboros.slnx --verify-no-changes
```

The SDK is pinned in `global.json` (.NET 11). Tests use xUnit v3 on Microsoft.Testing.Platform.
