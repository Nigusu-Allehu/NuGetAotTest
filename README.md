# NuGet AOT Compatibility Tests

Validates that NuGet.Core libraries are consumable from Native AOT applications without trim/AOT analysis warnings.

## How it works

Each subfolder contains a self-contained .NET `PublishAot` console app that references a NuGet library via `ProjectReference` and exercises its public API surface. During `dotnet publish`, the ILC (IL Compiler) performs trim and AOT analysis — any IL2026/IL3050 warnings from NuGet code indicate AOT-incompatible APIs.

The test projects use a `RuntimeHostConfigurationOption` to set `NuGet.UseSystemTextJsonDeserialization=true` with `Trim="true"`, enabling ILC to eliminate legacy Newtonsoft.Json code paths via feature switch dead-branch elimination.

## Running

```powershell
# Ensure vswhere is in PATH (required by ILC's native linker)
$env:PATH = "C:\Program Files (x86)\Microsoft Visual Studio\Installer;$env:PATH"

# Publish with AOT — warnings are the signal, not the binary
dotnet publish NuGet.Protocol\NuGet.Protocol.AotTest.csproj -c Release
```

## Expected output

Zero warnings from NuGet.Protocol code. Assembly-level warnings from third-party dependencies (Newtonsoft.Json, Microsoft.CSharp, System.Linq.Expressions) are expected and not actionable — they're rooted by public API type references.

## Structure

- `NuGet.Protocol/` — AOT test for NuGet.Protocol
