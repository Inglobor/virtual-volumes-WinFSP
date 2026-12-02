# Virtual Volumes WinFSP adapter plugin

## General information

This repository contains implementation of an adapter plugin that allows Virtual Volume runtime to expose volumes managed by the runtime in hosting file system. This particular adapter is based on WinFSP and requires WinFSP available in the system, which has to be Windows.

## Repository structure

### Modules

Repo contains a MSVS solution.

There are four C# projects in the solution:
- `WW.VV.Adapters.WinFSP` implements the adapter itself
- `WW.VV.Adapters.WinFSP.API` implements extensions to volume configuration builder which allow caller making the mount request to specify this adapter as the one to be used (along with any other adapter-specific configuration)
- `WW.VV.Adapters.WinFSP.Common` provides common types to above projects
- `WW.VV.Adapters.WinFSP.Loader` implements VV adapter plugin infrastructure and WinFSP runtime interop module lookup

### NuGet packages

- `WW.VV.Adapters.WinFSP.API` NuGet package is intended to be consumed by callers making mount request(s)
- `WW.VV.Adapters.WinFSP` NuGet package is intended to be consumed by test code making use of the adapter outside runtime's plugin framework - see `virtual-volumes-WinFSP-tests`

### Artifacts

Repository's GitHub releases expose adapter plugin itself (set of modules) to be used by the Virtual Volumes runtime.

## Usage

- Unpack the plugin archive to a folder where application hosting Virtual Volumes runtime expects plugins (e.g. `/Server/Plugins/Adapters`)
- Use extension methods from `VirtualVolumes.Adapters.WinFSP.API` in client making the mount request to specify `WinFSP` adapter for the volume
- Make the mount request to the application hosting the runtime 