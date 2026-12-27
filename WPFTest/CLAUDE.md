# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`WPFTest` is a WPF learning lab built from the book "Windows Presentation Foundation в .NET 4" (Мак-Дональд). It is a single-project solution (`WPFTest.sln` → `WPFTest/WPFTest.csproj`, namespace and assembly `WpfTest`, with a lowercase "pf"). It is a monorepo sandbox, so also see `../CLAUDE.md`.

The app shows a list of demos on the left, grouped by book chapter, and the selected demo on the right. Descriptions are in Russian. Chapters 32 (add-in model) and 33 (ClickOnce) are not covered because they are not a code demo.

## Build and run

The project is SDK-style and targets **net8.0-windows** (`UseWPF` and `UseWindowsForms`, the latter for `WindowsFormsHost`). It was migrated from .NET Framework 4.8. The book targets .NET 4, but every demo works unchanged. `CA1416` is suppressed because the app is Windows-only.

```powershell
dotnet build WPFTest.sln
dotnet run --project WPFTest
```

There are no unit tests. The smoke test is `WpfTest.exe --selftest`. It creates every demo in a window, writes `OK`/`FAIL` lines with stack traces to `selftest.txt` in `WPFTest/bin/Debug/net8.0-windows`, and exits. Run it after changing demos. It catches XAML load errors and exceptions thrown during `InitializeComponent`, but not behaviour behind clicks.

## Architecture

- `MainWindow` binds `DemoCatalog.All` through a `CollectionViewSource` grouped by `DemoInfo.Chapter`. It creates the selected demo with `Activator.CreateInstance` on each selection, so every demo needs a public parameterless constructor and keeps no state between selections. An exception from the constructor is shown in place of the demo.
- `Infrastructure/DemoCatalog.cs` is the registry. **Adding a demo means adding one `DemoInfo` line there.** The demo is a `UserControl` (`.xaml` + `.xaml.cs`) in `Demos/ChNN/`, in namespace `WpfTest.Demos`.
- SDK globbing compiles every `.cs` and `.xaml` file under the project folder automatically, so new files need no csproj edit.
- A demo may define helper classes (custom controls, converters, behaviors) in its own code-behind, for example `PercentBox`, `RadialPanel` and `Behaviors`. They are referenced from XAML through `xmlns:local="clr-namespace:WpfTest.Demos"`.
- `Infrastructure/SampleData.cs` holds the shared `Product` model (`INotifyPropertyChanged` through `ObservableObject`, plus `IDataErrorInfo`) and the `Category` tree, used by the data binding demos.
- Event handlers can fire during `InitializeComponent`, before later named elements are assigned (`Slider.ValueChanged`, `CanExecute`, custom routed events). Handlers that touch other named elements must null-check them. `--selftest` found this in two demos.
- `Properties/AssemblyInfo.cs` is kept, so `GenerateAssemblyInfo` is false. The template `Settings.*` files were removed in the migration, and `Properties/Resources.resx` remains.
