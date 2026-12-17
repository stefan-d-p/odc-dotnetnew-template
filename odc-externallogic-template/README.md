# ODCExternalLogic

An OutSystems Developer Cloud (ODC) External Logic library, created from the
**ODC External Logic Library** template.

## Solution structure

| Path | Content |
|---|---|
| `ODCExternalLogic.sln` | Solution with both projects |
| `ODCExternalLogic.Library/IExternalLogic.cs` | Interface with `[OSInterface]`: every method becomes a server action in ODC |
| `ODCExternalLogic.Library/ExternalLogic.cs` | Implementation of the interface |
| `ODCExternalLogic.Test/` | NUnit tests for the library |
| `publish.ps1` / `publish.sh` | Build, test and package the library as a ZIP for ODC |

## Build and test

Requires the .NET 10 SDK. The projects target `net10.0`, the version ODC expects for
External Logic libraries.

```
dotnet build
dotnet test
```

## Add a server action

1. Add a method to `IExternalLogic` and describe it with `[OSAction]` and `[OSParameter]`.
2. Implement it in `ExternalLogic`.
3. Add a test in `ODCExternalLogic.Test`.

```csharp
[OSAction(Description = "Greets a person by name", ReturnName = "Greeting")]
string Greet([OSParameter(Description = "Name to greet")] string name);
```

Things to keep in mind:

- **Supported types:** `string`, `int`, `long`, `bool`, `decimal`, `float`, `double`,
  `DateTime`, `byte[]`, structs marked with `[OSStructure]`, and `IEnumerable<T>` of these.
  Classes, enums, dictionaries and `Task`/`Task<T>` are not supported: actions must be
  synchronous.
- **Optional parameters** must be nullable and default to `null`, e.g. `string? subject = null`.
- **Library name and key:** `Name` in `[OSInterface]` is the library name in ODC. ODC
  identifies the library by its namespace plus that name, so renaming either one later
  creates a *new* library. If you must rename, set `OriginalName` to keep the existing key.
- **Runtime limits:** 95 seconds per call, 1 GB memory, 5.5 MB for inputs and outputs combined.

## Package for ODC

The publish scripts run the tests, publish the library for `linux-x64` (the runtime ODC uses)
and zip the *contents* of the publish folder. The result is `artifacts/ODCExternalLogic.zip`.

Windows (PowerShell):

```
powershell -ExecutionPolicy Bypass -File .\publish.ps1
```

macOS / Linux (requires `zip`):

```
bash publish.sh
```

Add `-SkipTests` (PowerShell) or `--skip-tests` (bash) to skip the tests.

## Upload to ODC

1. In the ODC Portal, open **External Logic** and upload `artifacts/ODCExternalLogic.zip`.
2. Review the detected actions and structures, then publish the library.
3. Add the library as a dependency in your ODC app and use its server actions.

See [Extend your apps with external logic] in the OutSystems documentation for details.

[Extend your apps with external logic]: https://success.outsystems.com/documentation/outsystems_developer_cloud/building_apps/extend_your_apps_with_external_logic/
