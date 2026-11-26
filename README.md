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
  `Presentation/NexusThemeColors.cs` and are recoloured when the theme changes.

## Responsive layout

Every page is a vertical scroller with no horizontal scroll, laid out with `{utu:Responsive}`: KPI cards are 2 x 2 on
phones and narrow windows and one row from 800 px; paired panels stack below 800 px (Maintenance below 1080 px);
tables keep a flexible first column and drop secondary columns on narrow widths. On phones the header and footer drop
secondary labels and the tab strip scrolls sideways.

![The Overview tab on a phone](.studiolive/screenshots/overview-dark-phone.png)
![The Production tab on a phone](.studiolive/screenshots/production-light-phone.png)

## Hot Design previews

`Nexus/HotDesignPreviews/` (compiled in Debug only) has Loading, Empty, Error and Data previews for every page.
`PreviewNexusService.cs` is a stub `INexusService` that never completes, returns nothing or throws; the Data previews
use `MockNexusService`.

![The Analytics tab](.studiolive/screenshots/analytics-dark-desktop.png)

![The Production tab](.studiolive/screenshots/production-light-desktop.png)

The data is simulated in `Services/MockNexusService.cs`; nothing leaves the device.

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
