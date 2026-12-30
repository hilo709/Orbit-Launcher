# Orbit Launcher

An open-source Windows desktop launcher and customization dashboard built with C# and WPF on .NET 8.

## Starter features
- Search and launch installed Start Menu shortcuts.
- Quick-launch buttons for common Windows tools.
- Read-only live CPU, RAM and system-drive monitoring.
- Desktop-inspired theme preset selectors: Windows 7/10/11, macOS, GNOME and KDE.
- Window opacity and accent selection controls.
- Links to Windows storage and startup settings.

> Theme selectors are visual preset choices in this starter build, not full operating-system emulation or a replacement for Windows Explorer/taskbar. Hardware readings are monitoring-only. No overclocking, registry edits, process termination, or security changes are performed.

## Build
Requirements: Windows 10/11 and the .NET 8 SDK.

```powershell
dotnet build .\OrbitLauncher\OrbitLauncher.csproj -c Release
dotnet run --project .\OrbitLauncher\OrbitLauncher.csproj
```

Publish a self-contained x64 build:

```powershell
dotnet publish .\OrbitLauncher\OrbitLauncher.csproj -c Release -r win-x64 --self-contained true
```

## License
MIT. See [LICENSE](LICENSE).
