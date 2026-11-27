# Nexus

An industrial-SCADA-style monitoring dashboard: production lines, maintenance, alerts, KPIs. Follows the system theme (Dark and Light), responsive from phone to wide desktop.

## What this shows

- **MVUX Model layer done well.** `OverviewModel.cs` is a `partial record` with `IFeed<DashboardMetrics>` / `IListFeed<ProductionLine>` / `IListFeed<Alert>` sourced from `INexusService` (singleton, mock implementation).
- **`FeedView` with all four templates.** Every list and metric surface is a `FeedView`; Progress / None / Error come from the shared styles in `Styles/NexusStates.xaml` (`NexusFeedViewStyle`, `NexusCompactFeedViewStyle`), with RELOAD / RETRY bound to the FeedView's `Refresh`.
- **Industrial-SCADA identity.** Space Grotesk + IBM Plex Mono type system. KPI cards with sparkline area-fills, status pills, a connection-dot pulse in the shell.
- **Dark and Light from one brand.** Material palette in `Styles/ColorPaletteOverride.xaml`; Nexus brushes alias it in `Styles/NexusTheme.xaml`, which also holds the app-specific colours per theme, tokens and the type ramp. C# colours (converters, LiveCharts) come through `Presentation/NexusThemeColors.cs`.
- **Lightweight TabBar styling** for the navigation chrome (TabBarItem / NavigationTabBar keys in `Styles/NexusTheme.xaml`).
- **Hot Design previews** for every page state in `HotDesignPreviews/` (Debug only).

## How to run

```powershell
dotnet run --project Nexus/Nexus.csproj -f net10.0-desktop
dotnet run --project Nexus/Nexus.csproj -f net10.0-browserwasm
```

Mock data lives in `Services/MockNexusService.cs` behind `INexusService`, held in memory for the session: every action (new batch, line start/stop, restock, work orders, settings, network config, users) changes it and is broadcast as an MVUX `EntityMessage`. No backend; nothing to configure. The root README lists every control and what it does.

## Target platforms

| TFM                | Verified | Notes                       |
|--------------------|:--------:|-----------------------------|
| `net10.0-desktop`  | yes      | Windows, macOS, Linux (Skia). |
| `net10.0-browserwasm` | yes   | WebAssembly; LiveCharts included. |

## Architecture at a glance

- **MVUX** for the Model layer (`UnoFeatures: MVUX`).
- `IHostBuilder` with `INexusService` → mock service registered as singleton.
- **Region-based navigation (Uno.Extensions).** `Shell.xaml` is a bootstrap `ContentControl`; `MainPage.xaml` carries the chrome (header / tabs / content region / footer) with `uen:Region.Attached="True"` on the root grid and `uen:Region.Navigator="Visibility"` on the content area. Each `utu:TabBarItem` carries `uen:Region.Name="<RouteName>"` matching a nested `RouteMap`. Routes are registered in `App.xaml.cs:RegisterRoutes` with `ReactiveViewModelMappings.ViewModelMappings` so MVUX `Model` records bind through their generated bindable proxies. Default route: `/Main/Overview`.
- Page code-behind is minimal: `InitializeComponent()` and `NexusThemeColors.Track(this)`; `MainPage` also runs the clock, the connection pulse and keeps the selected tab in view. Charts are redrawn after load and theme changes by `ChartThemeSync` (implicit `CartesianChart` style). Forms are `ContentDialog` routes (`NewBatch`, `NewWorkOrder`, `UserEditor`, `LineDetails`). The framework wires each page's `DataContext` via the `ViewMap<Page, Model>` registration.

## Known limitations

- **No mobile heads.** Desktop and WebAssembly only; `Platforms/Android` / `iOS` are not present.
- **Localization covers the shell + signature panel titles, not the whole UI.** `Strings/en|es|fr|pt-BR/Resources.resw` carry 16 strings each — five tab labels (`Shell_Tab_*`), the brand subtitle, sys-time/connected/footer labels, and one panel title per page (e.g. `Pages_Overview_ProductionLines`). Table headers, mock-data row content, and template-internal text remain unlocalized.
- **Phone tab strip scrolls.** Below 600 px the five tab labels do not fit, so the strip scrolls sideways; the selected tab is brought into view.
- **Dialogs follow the app theme.** A `ContentDialog` opens in the application theme; a theme set only on the window content (as the test harness does) does not reach it.
- **Connection-dot pulse uses an explicit three-keyframe loop** (`AutoReverse` is not implemented on Skia desktop). `MainPage.xaml.cs:StartConnectionPulse` drives Opacity 1.0 -> 0.5 -> 1.0 over 2 s with `SineEase`, on a Storyboard with `RepeatBehavior=Forever`.

## Stack

Uno.Sdk `6.7.49` · LiveCharts `2.0.5` · `UnoFeatures`: Material, Dsp, Svg, Hosting, Toolkit, Logging, MVUX, Configuration, HttpKiota, Serialization, Localization, Navigation, ThemeService, SkiaRenderer.
