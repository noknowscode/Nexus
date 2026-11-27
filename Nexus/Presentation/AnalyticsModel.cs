using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using CommunityToolkit.Mvvm.Messaging;
using Nexus.Services;
using Uno.Extensions.Reactive.Messaging;

namespace Nexus.Presentation;

public partial record AnalyticsModel(INexusService Nexus, IMessenger Messenger)
{
    // OEE / MTBF / MTTR / FPY headline metrics from the service.
    public IFeed<AnalyticsMetrics> Metrics => Feed.Async(Nexus.GetAnalyticsMetricsAsync);

    // Per-line rows for the comparison matrix; follow line start/stop from the Production page.
    public IListState<ProductionLine> Lines => ListState.Async(this, Nexus.GetProductionLinesAsync).Observe(Messenger, l => l.Id);

    /// <summary>Outcome of the last COPY CSV, shown next to the matrix title.</summary>
    public IState<string> ReportStatus => State.Value(this, () => string.Empty);

    /// <summary>COPY CSV: puts the line comparison matrix on the clipboard as CSV.</summary>
    public async ValueTask CopyReport(CancellationToken ct)
    {
        var lines = await Nexus.GetProductionLinesAsync(ct);
        var rows = lines.Select(l => FormattableString.Invariant($"{l.Id},{l.Name},{l.Status},{l.OutputPercent:F0},{l.Temperature:F1},{l.Pressure:F1}"));
        await ClipboardCsv.CopyAsync("line,name,status,output_percent,temp_c,pressure_bar", rows);
        await ReportStatus.SetAsync($"{lines.Count} lines copied", ct);
    }

    // Chart colours are theme resources (Styles/NexusTheme.xaml); NexusThemeColors recolours the
    // paints on theme change and AnalyticsPage redraws the charts.
    private const string Success = "NexusSuccessColor";
    private const string Info = "NexusInfoColor";
    private const string Danger = "NexusDangerColor";
    private const string Axis = "NexusChartAxisColor";

    // KPI card sparklines
    public ISeries[] OeeSeries { get; } = CreateSparklineSeries(
        [82.1, 83.4, 84.2, 84.8, 85.1, 84.9, 85.2, 85.4],
        Success);

    public ISeries[] AvailabilitySeries { get; } = CreateSparklineSeries(
        [90.2, 91.0, 91.4, 91.8, 92.0, 91.6, 91.9, 92.1],
        Success);

    public ISeries[] PerformanceSeries { get; } = CreateSparklineSeries(
        [93.5, 94.2, 94.8, 95.1, 95.4, 95.6, 95.5, 95.8],
        Success);

    public ISeries[] QualitySeries { get; } = CreateSparklineSeries(
        [97.2, 97.1, 97.0, 96.9, 97.1, 96.9, 96.7, 96.8],
        Danger);

    public Axis[] SparklineXAxis { get; } =
    [
        new Axis
        {
            IsVisible = false,
            ShowSeparatorLines = false,
            Padding = new LiveChartsCore.Drawing.Padding(0)
        }
    ];

    public Axis[] SparklineYAxis { get; } =
    [
        new Axis
        {
            IsVisible = false,
            ShowSeparatorLines = false,
            Padding = new LiveChartsCore.Drawing.Padding(0)
        }
    ];

    private static ISeries[] CreateSparklineSeries(double[] values, string colorKey)
    {
        return
        [
            new LineSeries<double>
            {
                Values = values,
                Fill = NexusThemeColors.Paint(colorKey, alpha: 30),
                Stroke = NexusThemeColors.Paint(colorKey, 2),
                GeometryFill = null,
                GeometryStroke = null,
                GeometrySize = 0,
                LineSmoothness = 0.5
            }
        ];
    }

    public ISeries[] ProductionTrendSeries { get; } =
    [
        new LineSeries<double>
        {
            Name = "Output",
            Values = [4250, 4180, 4320, 4150, 4480, 4520, 4380],
            Fill = NexusThemeColors.Paint(Success, alpha: 40),
            Stroke = NexusThemeColors.Paint(Success, 2),
            GeometryFill = NexusThemeColors.Paint(Success),
            GeometryStroke = NexusThemeColors.Paint(Success, 2),
            GeometrySize = 6,
            LineSmoothness = 0.3
        },
        new LineSeries<double>
        {
            Name = "Target",
            Values = [4200, 4200, 4200, 4200, 4200, 4200, 4200],
            Fill = null,
            Stroke = Dashed(NexusThemeColors.Paint(Info, 2)),
            GeometryFill = null,
            GeometryStroke = null,
            GeometrySize = 0,
            LineSmoothness = 0
        }
    ];

    public Axis[] ProductionTrendXAxis { get; } =
    [
        new Axis
        {
            Labels = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"],
            LabelsPaint = NexusThemeColors.Paint(Axis),
            SeparatorsPaint = NexusThemeColors.Paint(Axis, alpha: 30),
            TicksPaint = NexusThemeColors.Paint(Axis, alpha: 50),
            TextSize = 11
        }
    ];

    public Axis[] ProductionTrendYAxis { get; } =
    [
        new Axis
        {
            LabelsPaint = NexusThemeColors.Paint(Axis),
            SeparatorsPaint = NexusThemeColors.Paint(Axis, alpha: 30),
            TicksPaint = NexusThemeColors.Paint(Axis, alpha: 50),
            TextSize = 11,
            MinLimit = 3800,
            MaxLimit = 4800,
            Labeler = value => $"{value:N0}"
        }
    ];

    private static SolidColorPaint Dashed(SolidColorPaint paint)
    {
        paint.PathEffect = new DashEffect([6, 4]);
        return paint;
    }
}
