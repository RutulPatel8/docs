---
title: .NET Runtime Identifier (RID) catalog
description: Learn about the runtime identifier (RID) and how RIDs are used in .NET.
ms.date: 12/15/2026
ms.custom: linux-related-content
---
# .NET RID Catalog

RID is short for *runtime identifier*. RID values are used to identify target platforms where the application runs.
They're used by .NET packages to represent platform-specific assets in NuGet packages. The following values are examples of RIDs: `linux-x64`, `win-x64`, or `osx-x64`.
For the packages with native dependencies, the RID designates on which platforms the package can be restored.

A single RID can be set in the [`<RuntimeIdentifier>`](project-sdk/msbuild-props.md#runtimeidentifier) element of your project file. Multiple RIDs can be defined as a semicolon-delimited list in the project file's [`<RuntimeIdentifiers>`](project-sdk/msbuild-props.md#runtimeidentifiers) element. They're also used via the `--runtime` option with the following [.NET CLI commands](./tools/index.md):

- [dotnet build](./tools/dotnet-build.md)
- [dotnet clean](./tools/dotnet-clean.md)
- [dotnet pack](./tools/dotnet-pack.md)
- [dotnet publish](./tools/dotnet-publish.md)
- [dotnet restore](./tools/dotnet-restore.md)
- [dotnet run](./tools/dotnet-run.md)
- [dotnet store](./tools/dotnet-store.md)

## RID graph

The RID graph defines which runtime identifiers NuGet can fall back to when a package doesn't provide assets for the requested RID. Starting in .NET 8, the SDK defaults to the [smaller portable RID graph](./compatibility/sdk/8.0/rid-graph.md) during package restore. Portable RIDs, such as `linux-x64` and `osx-arm64`, apply across OS versions or distributions.

During restore, NuGet first looks for assets with the requested RID. If there's no exact match, NuGet considers compatible RIDs in the fallback order defined by the graph. In [PortableRuntimeIdentifierGraph.json](https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.NETCore.Platforms/src/PortableRuntimeIdentifierGraph.json), each `"#import"` entry lists the immediate fallbacks for a RID.

The following example is the actual entry for the `osx-x64` RID:

```json
"osx-x64": {
    "#import": [ "osx", "unix-x64" ]
}
```

For `osx-x64`, NuGet looks for `osx-x64` assets first and can fall back to assets for compatible RIDs such as `unix-x64`.

The following example shows part of the portable RID graph:

```
    linux-arm64     linux-x64
         |     \   /     |
         |     linux     |
         |       |       |
    unix-arm64   |    unix-x64
             \   |   /
               unix
                 |
                any
                 |
                base
```

Alternatively, you can use the [RidGraph](https://github.com/0xced/RidGraph) tool to easily visualize the RID graph (or any subset of the graph).

In the portable graph, `any` imports `base`, which has no fallbacks.

### Compatibility with the legacy RID graph

.NET 7 and earlier used the larger [legacy RID graph](https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.NETCore.Platforms/src/runtime.json), which included version-specific and distribution-specific identifiers, such as `ubuntu.22.04-x64`. The legacy graph is frozen. For migration guidance and the SDK compatibility switch, see [Smaller RID graph](./compatibility/sdk/8.0/rid-graph.md).

Starting in .NET 8, the runtime also [selects RID-specific assets using a known set of portable RIDs](./compatibility/deployment/8.0/rid-asset-list.md). If your app uses package assets that might be ignored at run time, see [NETSDK1206](./tools/sdk-errors/netsdk1206.md). For the RID reported by <xref:System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier?displayProperty=nameWithType>, see [RuntimeIdentifier returns platform for which runtime was built](./compatibility/core-libraries/8.0/runtimeidentifier.md).

### RID naming and casing

There are some considerations about RIDs that you have to keep in mind when working with them:

- Don't try to parse RIDs to retrieve component parts.
- Use RIDs that are already defined for the platform.
- The RIDs need to be specific, so don't assume anything from the actual RID value.
- Don't build RIDs programmatically unless absolutely necessary.

  Some apps need to compute RIDs programmatically. If so, the computed RIDs must match the catalog exactly, including in casing. RIDs with different casing would cause problems when the OS is case sensitive, for example, Linux, because the value is often used when constructing things like output paths. For example, consider a custom publishing wizard in Visual Studio that relies on information from the solution configuration manager and project properties. If the solution configuration passes an invalid value, for example, `ARM64` instead of `arm64`, it could result in an invalid RID, such as `win-ARM64`.

## Using RIDs

To be able to use RIDs, you have to know which RIDs exist. For the latest and complete version, see the [PortableRuntimeIdentifierGraph.json](https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.NETCore.Platforms/src/PortableRuntimeIdentifierGraph.json) in the [`dotnet/runtime`](https://github.com/dotnet/runtime) repository.

RIDs that are considered 'portable'&mdash;that is, aren't tied to a specific version or OS distribution&mdash;are the recommended choice. This means that portable RIDs should be used for both [building a platform-specific application](./deploying/index.md#native-dependencies) and [creating a NuGet package with RID-specific assets](/nuget/create-packages/supporting-multiple-target-frameworks#architecture-specific-folders).

### Loading assets for a specific OS version or distribution

.NET no longer attempts to provide first-class support for resolving dependencies that are specific to an OS version or distribution. If your application or package needs to load different assets based on OS version or distribution, it should implement the logic to conditionally load assets.

To get information about the platform, use <xref:System.OperatingSystem?displayProperty=nameWithType> APIs. On Windows and macOS, <xref:System.Environment.OSVersion?displayProperty=nameWithType> will [return the operating system version](./compatibility/core-libraries/5.0/environment-osversion-returns-correct-version.md). On Linux, it may be the kernel version&mdash;to get the Linux distro name and version information, the recommended approach is to read the */etc/os-release* file.

.NET provides various extension points for customizing loading logic&mdash;for example, <xref:System.Runtime.InteropServices.NativeLibrary.SetDllImportResolver(System.Reflection.Assembly,System.Runtime.InteropServices.DllImportResolver)?displayProperty=nameWithType>, <xref:System.Runtime.Loader.AssemblyLoadContext.ResolvingUnmanagedDll?displayProperty=nameWithType>, <xref:System.Runtime.Loader.AssemblyLoadContext.Resolving?displayProperty=nameWithType>, and <xref:System.AppDomain.AssemblyResolve?displayProperty=nameWithType>. These can be used to load the asset corresponding to the current platform.

## Known RIDs

The following list shows a small subset of the most common RIDs used for each OS. For the latest and complete version, see the [PortableRuntimeIdentifierGraph.json](https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.NETCore.Platforms/src/PortableRuntimeIdentifierGraph.json) in the [`dotnet/runtime`](https://github.com/dotnet/runtime) repository.

### Windows RIDs

- `win-x64`
- `win-x86`
- `win-arm64`

For more information, see [Install .NET on Windows](install/windows.md#supported-versions).

### Linux RIDs

- `linux-x64` (Most desktop distributions like CentOS Stream, Debian, Fedora, Ubuntu, and derivatives)
- `linux-musl-x64` (Lightweight distributions using [musl](https://wiki.musl-libc.org/projects-using-musl.html) like Alpine Linux)
- `linux-musl-arm64` (Used to build Docker images for 64-bit Arm v8 and minimalistic base images)
- `linux-arm` (Linux distributions running on Arm like Raspbian on Raspberry Pi Model 2+)
- `linux-arm64` (Linux distributions running on 64-bit Arm like Ubuntu Server 64-bit on Raspberry Pi Model 3+)
- `linux-bionic-arm64` (Distributions using Android's bionic libc, for example, Termux)
- `linux-loongarch64` (Linux distributions running on LoongArch64)

For more information, see [.NET dependencies and requirements](./install/linux.md).

### macOS RIDs

macOS RIDs use the older "OSX" branding.

- `osx` (For universal binaries supporting both x64 and arm64)
- `osx-x64`
- `osx-arm64`

For more information, see [.NET dependencies and requirements](./install/macos.md).

### iOS RIDs

- `ios-arm64`
- `iossimulator-arm64`
- `iossimulator-x64`

### Android RIDs

- `android-arm64`
- `android-arm`
- `android-x64`
- `android-x86`

## See also

- [Runtime IDs](https://github.com/dotnet/runtime/blob/main/src/libraries/Microsoft.NETCore.Platforms/readme.md)
