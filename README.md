# Nexus

**Owner:** Matthew Mattei (@noknowscode) · **Status:** ready for review

**What it is:** Nexus is an industrial SCADA-style monitoring console for Uno Platform: KPIs, production lines, batches,
maintenance work orders, analytics charts and settings across five tabs, fed by MVUX feeds over a mock service.

![The Overview tab, dark](.studiolive/screenshots/overview-dark-desktop.png)

![The Overview tab, light](.studiolive/screenshots/overview-light-desktop.png)

## What it shows

- **Five tabs** under one header and footer: Overview, Production, Analytics, Maintenance and Settings, each a page
  loaded into a content region by Navigation Extensions from a Toolkit `TabBar`.
- **`FeedView` state coverage:** every list and metric surface is a `FeedView` with designed loading, empty (message
  plus RELOAD) and error (message plus RETRY, which calls the FeedView's `Refresh`) states. The templates are shared
  in `Styles/NexusStates.xaml`.
- **MVUX models:** each page has a `partial record` model that exposes `IFeed` / `IListFeed` from a singleton mock
  `INexusService`.
- **Charts two ways:** the Overview KPI sparklines are plain `Polyline` and `Polygon` shapes; the Analytics page uses
  LiveCharts 2 (`CartesianChart`) for its metric sparklines and the 7-day production trend.
- **Industrial identity:** Space Grotesk and IBM Plex Mono, status pills, a pulsing connection dot, a live clock and a
  sliding tab underline.

## Every control does something

The mock service (`Services/MockNexusService.cs`) keeps the plant in memory for the session. Every change is sent as an
MVUX `EntityMessage`, and each page's lists observe those messages, so a line stopped on Production shows as stopped on
Overview and Analytics too. Forms open as `ContentDialog`s through Navigation Extensions (`Navigation.Request="!Route"`).
The primary button stays disabled until the form is valid.

| Page | Control | What it does |
|---|---|---|
| Shell | 5 tabs | Region navigation to the page; on phones the strip scrolls and the selected tab is brought into view |
| Overview | VIEW ALL | Navigates to the Production tab (all lines as cards) |
| Overview | COPY CSV (system log) | Copies the log to the clipboard as CSV and shows "N events copied" |
| Production | + NEW BATCH | Dialog (product, quantity, priority, validated); QUEUE BATCH adds `B-2024-0NN` to the queue |
| Production | REORDER | Restocks low materials through a purchase order (`PO-10NN received: …`) |
| Production | DETAILS (line card) | Line details dialog for that line; CLOSE dismisses it |
| Production | STOP / START / RELEASE (line card) | Stops a running line, starts a standby one, releases one from maintenance; Overview and Analytics follow |
| Analytics | COPY CSV (line matrix) | Copies the line comparison matrix to the clipboard as CSV |
| Maintenance | + NEW ORDER | Dialog (equipment, type, days, technician, validated); CREATE ORDER adds `WO-0NN` |
| Maintenance | ORDER (spare parts) | Restocks low spare parts through a purchase order |
| Maintenance | SCHEDULE SERVICE | Books a preventive order for each machine under 90% health without an open order and moves its next service date |
| Settings | Automatic backup, Email alerts, Sound alerts | Save to the stored settings as they change ("Saved hh:mm:ss") |
| Settings | SCADA address, port, database server + APPLY | Validated as you type (IPv4, 1–65535, host name); APPLY saves them |
| Settings | TEST | Runs a connection test against the saved endpoint and updates status, latency, uptime and packets |
| Settings | + ADD USER / EDIT | User dialog (name, email, role, active, validated); SAVE adds `U0NN` or updates the row |
| Any panel | RETRY / RELOAD | Refreshes that panel's feed from the FeedView error and empty states |

## Theming

Nexus follows the system theme (no forced `RequestedTheme`, no in-app toggle). Dark is the original near-black
console; Light is a steel-grey light console with darker accents so status text keeps AA contrast.

- `Styles/ColorPaletteOverride.xaml` (source: `ColorPaletteOverride.json`) holds the brand in Material roles for Light
  and Dark, wired through `MaterialToolkitTheme.Colors` (`ThemeColors OverrideSource`), so Studio's Themes tab
  rebrands the app. IBM Plex Mono is the Material `DefaultFontFamily`.
- `Styles/NexusTheme.xaml` aliases the Nexus surface, text and border brushes to those roles and defines the
  app-specific colours per theme (status, chart, logo and panel-edge colours), plus the spacing, column and size tokens,
  the `Nexus*Style` type ramp (based on the Material styles) and the control styles. Pages use no hex colours and no
  font-size literals.
- Colours used from C# (status converters, LiveCharts paints) come from the same dictionaries through
  `Presentation/NexusThemeColors.cs` and are recoloured when the theme changes. `Presentation/ChartThemeSync.cs`
  redraws each LiveCharts chart after it loads and after every theme change. LiveCharts 2.0.5 measures at most once per
  frame and also measures on theme change, so a chart that changes theme while loading would otherwise keep its empty
  default axes.

## Responsive layout

Every page is a vertical scroller with no horizontal scroll, laid out with `{utu:Responsive}`: KPI cards are 2 x 2 on
phones and narrow windows and one row from 800 px; paired panels stack below 800 px (Maintenance below 1080 px);
tables keep a flexible first column and drop secondary columns on narrow widths. On phones the header and footer drop
secondary labels. Below 800 px the tab strip packs its labels, and on phones it scrolls sideways with the selected tab
kept in view. The Toolkit's default breakpoints (600 / 800 / 1080) are used throughout.

![The Overview tab on a phone](.studiolive/screenshots/overview-dark-phone.png)
![The Production tab on a phone](.studiolive/screenshots/production-light-phone.png)

## Hot Design previews

`Nexus/HotDesignPreviews/` (compiled in Debug only) has Loading, Empty, Error and Data previews for every page.
`PreviewNexusService.cs` is a stub `INexusService` that never completes, returns nothing or throws; the Data previews
use `MockNexusService`.

![The Analytics tab](.studiolive/screenshots/analytics-dark-desktop.png)

![The Production tab](.studiolive/screenshots/production-light-desktop.png)

The data is simulated in `Services/MockNexusService.cs` and kept in memory for the session; nothing leaves the device.

## Built with

- Uno Platform single project on Uno.Sdk 6.7.49 (pinned in `global.json`), with desktop (`net10.0-desktop`) and
  WebAssembly (`net10.0-browserwasm`) heads; LiveCharts runs on both.
  It stays on Uno 6 because LiveCharts has no Uno 7 build yet.
- **MVUX** for the models, **Navigation Extensions** with region navigation, the **Toolkit** `TabBar`, **Material**
  through `MaterialToolkitTheme`, and **LiveCharts 2.0.5** (`LiveChartsCore.SkiaSharpView.Uno.WinUI`).
- Localization: the shell and one panel title per page come from `Strings/<culture>/Resources.resw` (en, es, fr,
  pt-BR).

## Run it

You need the .NET 10 SDK; the Uno.Sdk version comes from `global.json`.

```bash
dotnet run --project Nexus/Nexus.csproj -f net10.0-desktop
dotnet run --project Nexus/Nexus.csproj -f net10.0-browserwasm
```

The project's own notes, including its known limitations, are in [`Nexus/ReadMe.md`](Nexus/ReadMe.md); the design
brief is [`nexus-project-brief.md`](nexus-project-brief.md) and the design docs are under [`docs/`](docs/).
