# DubUrl.Adomd

ADOMD.NET connectivity for Microsoft Analysis Services, Power BI and Azure Analysis Services, including DAX and MDX support.

Install with `dotnet add package DubUrl.Adomd`. See the [DubUrl documentation](https://seddryck.github.io/DubUrl/docs/adomd-providers/) for connection URL examples.

This repository builds and tests the independently versioned extension against DubUrl Core packages. The live provider QA runs on Windows against Analysis Services and Power BI Desktop.

## Development and CI

Unit tests target .NET 8, 9 and 10. Run `dotnet test DubUrl.Adomd.sln -c Release`. The shared QA contracts are checked out by CI from the pinned DubUrl.Providers commit. The provider QA workflow can also be called by Core with its exact candidate commit; the local source map forces Core packages to come from the candidate feed.

The release workflow uses GitVersion starting at 0.90.0. Enable the `ENABLE_NUGET_PUBLISHING` repository variable only after the combined Core extraction PR has merged and NuGet trusted publishing has been configured for this repository. This prevents competing publishers during cutover. PR and Core candidate runs never publish.

During the coordinated cutover, CI uses the pinned Core source candidate until the first release of the separated Core/Querying packages is available. Enabling publishing switches ordinary builds to the pinned published dependency version.
