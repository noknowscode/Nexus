# Nexus

**Owner:** Matthew Mattei (@noknowscode) · **Status:** ready for review

**What it is:** Nexus is an industrial SCADA-style monitoring console for Uno Platform: KPIs, production lines, batches,
maintenance work orders, analytics charts and settings across five tabs, fed by MVUX feeds over a mock service.

![The Overview tab](.studiolive/screenshots/overview-desktop.png)

## What it shows

- **Five tabs** under one header and footer: Overview, Production, Analytics, Maintenance and Settings, each a page
  loaded into a content region by Navigation Extensions from a Toolkit `TabBar`.
- **`FeedView` state coverage:** every list and metric surface fills the progress, error, none and value templates.
- **MVUX models:** each page has a `partial record` model that exposes `IFeed` / `IListFeed` from a singleton mock
  `INexusService`.
- **Charts two ways:** the Overview KPI sparklines are plain `Polyline` and `Polygon` shapes; the Analytics page uses
  LiveCharts 2 (`CartesianChart`) for its metric sparklines and the 7-day production trend.
- **Industrial identity:** Space Grotesk and IBM Plex Mono, status pills, a pulsing connection dot, a live clock and a
  sliding tab underline.

![The Analytics tab](.studiolive/screenshots/analytics-desktop.png)

![The Production tab](.studiolive/screenshots/production-desktop.png)

The data is simulated in `Services/MockNexusService.cs`; nothing leaves the device.

## Built with

- Uno Platform single project on Uno.Sdk 6.7.49 (pinned in `global.json`), desktop head only (`net10.0-desktop`).
  It stays on Uno 6 because LiveCharts has no Uno 7 build yet.
- **MVUX** for the models, **Navigation Extensions** with region navigation, the **Toolkit** `TabBar`, **Material**
  through `MaterialToolkitTheme`, and **LiveCharts 2.0.5** (`LiveChartsCore.SkiaSharpView.Uno.WinUI`).
- Localization: the shell and one panel title per page come from `Strings/<culture>/Resources.resw` (en, es, fr,
  pt-BR).

## Run it

You need the .NET 10 SDK; the Uno.Sdk version comes from `global.json`.

```bash
dotnet run --project Nexus/Nexus.csproj -f net10.0-desktop
```

The project's own notes, including its known limitations, are in [`Nexus/ReadMe.md`](Nexus/ReadMe.md); the design
brief is [`nexus-project-brief.md`](nexus-project-brief.md) and the design docs are under [`docs/`](docs/).
