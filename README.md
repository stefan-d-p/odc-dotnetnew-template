# OutSystems Developer Cloud External Logic Template

This repository contains a dotnet new template for OutSystems Developer Cloud External Logic.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). The generated projects target `net10.0`, the version ODC expects for External Logic libraries.

To install

- Clone this repository
- Change into odc-externallogic-template path

Run the following command

```
dotnet new install .\
```

This adds a new dotnet template **ODC External Logic Library** with a shortname **odc**

Alternatively, install it from the NuGet package (see [Create the NuGet package](#create-the-nuget-package)):

```
dotnet new install WithoutSystems.OutSystems.Templates.1.0.0.nupkg
```

To create a new solution run the following command

```
dotnet new odc --name <YourSolutionName>
```

This creates a new folder _YourSolutionName_ containing the solution _YourSolutionName.sln_ with two projects.

- The library project
- A NUnit testproject

with the sample actions **Echo** and **ToUpperCase** and corresponding tests. **ToUpperCase** reads and creates an ODC File through the File Storage SDK. Its test uses the in-memory File Storage provider in the test project, so it runs without ODC.

It also contains the scripts `publish.ps1` (Windows) and `publish.sh` (macOS/Linux). They run the tests, publish the library for `linux-x64` and create the ZIP file to upload to ODC in `artifacts/`. The generated solution's README describes how to use them.

## Create the NuGet package

`WithoutSystems.OutSystems.Templates.csproj` in the repository root packs the template as a NuGet template package. Run from the repository root:

```
dotnet pack WithoutSystems.OutSystems.Templates.csproj -o artifacts
```

This creates `artifacts/WithoutSystems.OutSystems.Templates.<version>.nupkg`. Increase `PackageVersion` in the project file for every new release. To update an installed package, run `dotnet new install` with the new package again.

See _Extend your apps with external logic_ in the OutSystems ODC Documentation on how to pack and upload your external logic library -> [OutSystems Documentation]

[OutSystems Documentation]: https://success.outsystems.com/documentation/outsystems_developer_cloud/building_apps/extend_your_apps_with_external_logic/
