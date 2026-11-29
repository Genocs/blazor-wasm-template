# .NET and NuGet upgrade action plan

Applied on the local branch. SDK pin is `10.0.404` with `rollForward: latestFeature`. Microsoft packages that were on `9.0.10` are on `10.0.15`. NSwag uses `NSwagExe_Net100`. Docker and both CI trees use .NET 10. The template pack TFM is `net10.0`. Package version `3.0.0` is unchanged. MudBlazor stays on `8.15.0` and MediatR stays on `15.0.0`. MSAL login after publish was not smoke-tested.

This document records the version inventory at the time the plan was written., the risks of aligning the template with .NET 10, and a staged upgrade sequence. It does not change project files, Dockerfiles, or workflows. Apply those edits only when the upgrade is explicitly requested.

## Current state

App projects already declare `net10.0`:

- [src/template/src/Host/Host.csproj](../src/template/src/Host/Host.csproj)
- [src/template/src/Client/Client.csproj](../src/template/src/Client/Client.csproj)
- [src/template/src/Infrastructure/Infrastructure.csproj](../src/template/src/Infrastructure/Infrastructure.csproj)
- [src/template/src/Shared/Shared.csproj](../src/template/src/Shared/Shared.csproj)

Everything that runs and ships the template is still on .NET 9:

- [src/template/global.json](../src/template/global.json) pins SDK `9.0.10` (`rollForward: latestMajor`, `allowPrerelease: true`).
- [src/template/src/Host/Dockerfile](../src/template/src/Host/Dockerfile) uses `aspnet:9.0` and `sdk:9.0`.
- GitHub Actions and Azure Pipelines (repo root and `src/template`) set `dotnet-version` / SDK `9.0.x`.
- [src/Package.Template.csproj](../src/Package.Template.csproj) targets `net9.0`, package version `3.0.0`, and release notes say “Updated to .NET 9”.
- [src/README_NUGET.md](../src/README_NUGET.md) and [CHANGELOG.md](../CHANGELOG.md) still document .NET 9.

### Package split

ASP.NET / Blazor / SignalR / Localization are on `10.0.15`:

- `Microsoft.AspNetCore.Components.WebAssembly` (`10.0.15`)
- `Microsoft.AspNetCore.Components.WebAssembly.DevServer` (`10.0.15`)
- `Microsoft.AspNetCore.Components.WebAssembly.Server` (`10.0.15`)
- `Microsoft.AspNetCore.Components.Authorization` (`10.0.15`)
- `Microsoft.AspNetCore.SignalR.Client` (`10.0.15`)
- `Microsoft.Extensions.Localization` (`10.0.15`)

Still on `9.0.10`:

- `Microsoft.Authentication.WebAssembly.Msal`
- `Microsoft.Extensions.Caching.Memory`
- `Microsoft.Extensions.Http` (Client and Infrastructure)
- `Microsoft.AspNetCore.WebUtilities`

Third-party and analyzers:

| Package | Version | Where |
| --- | --- | --- |
| MudBlazor | 8.15.0 | Client, Infrastructure |
| MediatR | 15.0.0 | Infrastructure |
| MediatR.Courier | 7.0.1 | Infrastructure |
| Mapster | 10.0.14 | Client |
| Newtonsoft.Json | 13.0.4 | Infrastructure |
| Blazored.LocalStorage | 4.5.0 | Infrastructure |
| NSwag.MSBuild | 14.8.0 | Infrastructure |
| Microsoft.VisualStudio.Azure.Containers.Tools.Targets | 1.23.0 | Host |
| Roslynator.Analyzers | 5.0.1 | Directory.Build.props |
| StyleCop.Analyzers | 1.3.180 | Directory.Build.props |

The NSwag target in Infrastructure.csproj still calls `$(NSwagExe_Net80)`.

## Concerns

### SDK vs TFM mismatch

A `net10.0` project with `global.json` at 9.0.10 only builds because `rollForward` is `latestMajor`. CI images that install only `9.0.x` cannot compile `net10.0`. Docker `sdk:9.0` has the same failure.

When implementing, pin `global.json` to the installed 10.0.x SDK (exact patch checked on the machine at execution time) and set `rollForward` to `latestFeature` so prerelease majors are not pulled in. Set `allowPrerelease` to `false` unless a prerelease SDK is required.

### Keep Microsoft packages on one band

Move the four `9.0.10` packages to the same `10.0.*` patch as `Microsoft.AspNetCore.Components.WebAssembly` (`10.0.15` today, or whatever `dotnet list package --outdated` reports as the latest stable 10.0). Mixing 9 and 10 shared frameworks causes restore warnings and runtime type conflicts in WASM.

### MSAL trim

Client.csproj already roots `Microsoft.Authentication.WebAssembly.Msal` because publish trimming breaks login. Bumping that package from 9.0.10 to 10.x can change what is trimmed. Smoke-test interactive login and the `authentication/login-failed` path after publish, and keep the trimmer root until that passes.

### NSwag executable

`NSwagExe_Net80` does not match the TFM. After upgrading NSwag.MSBuild, switch the MSBuild property to the net10 executable the package actually defines (confirm the property name in the package’s `.props`, typically `NSwagExe_Net100`). Regenerating the API client can change generated code; treat that as a separate diff.

### MudBlazor

Stay on the latest 8.x patch unless a deliberate major bump is chosen. A MudBlazor 9 upgrade is a UI breaking change (components, theming, dialogs) and should not ride along with the framework alignment.

### MediatR 15

The template is already on MediatR 15 (Lucky Penny license). Do not jump major versions in this pass. Consumers of the generated app inherit that license.

### StyleCop.Analyzers

`StyleCop.Analyzers` 1.3.180 is unmaintained. Newer SDK analyzers can emit new warnings. Leave the package unless the build breaks. Warning cleanup is separate from the version bump.

### Template pack TFM

`Package.Template.csproj` `net9.0` only affects packing the template nupkg, not the generated app. Move it to `net10.0` in the same change so `dotnet pack` uses the same SDK as CI. Bump `PackageVersion` and release notes only when a release is requested.

### Duplicate workflow trees

Root `.github` / `.azure` and the copies under `src/template` must stay in sync. If only one tree is updated, published apps keep a .NET 9 pipeline.

## Action sequence

1. Record latest stable versions with `dotnet list src/template package --outdated` (and NuGet for packages that are current but on the wrong major).
2. Install and pin the .NET 10 SDK in `global.json`. Update Dockerfile base images to `10.0`. Update `setup-dotnet` and Azure Pipelines SDK version in both workflow trees.
3. Align Microsoft.* packages to one `10.0.*` version. Bump patch-level third-party packages that restore cleanly (Mapster, Newtonsoft.Json, Blazored.LocalStorage, Containers.Tools.Targets, NSwag.MSBuild). Leave MudBlazor on the latest 8.x and MediatR on 15.x unless restore forces otherwise.
4. Fix the NSwag MSBuild property. Do not regenerate the client unless the NSwag target is run on purpose.
5. Set the template pack TFM to `net10.0`. Update README_NUGET prerequisite text and CHANGELOG as documentation of the alignment. Do not bump the NuGet package version unless a release is requested.
6. Verify with `dotnet restore` and `dotnet build` on `src/template`, `dotnet pack` of `src/Package.Template.csproj`, and a published WASM smoke check of MSAL login if that package moved.

## Out of scope of this document

Editing csproj, Docker, or CI files. Those happen only when the upgrade is executed.
