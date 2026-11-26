using LiveChartsCore.Kernel;
using LiveChartsCore.SkiaSharpView.WinUI;

namespace Nexus.Presentation;

public sealed partial class AnalyticsPage : Page
{
    public AnalyticsPage()
    {
        this.InitializeComponent();
        NexusThemeColors.Track(this);
        Loaded += (_, _) =>
        {
            NexusThemeColors.ThemeChanged += OnThemeChanged;
            OnThemeChanged(this, EventArgs.Empty);
        };
        Unloaded += (_, _) => NexusThemeColors.ThemeChanged -= OnThemeChanged;
        ActualThemeChanged += (_, _) => OnThemeChanged(this, EventArgs.Empty);
    }

    // Chart paints are recoloured in place by NexusThemeColors. LiveCharts re-applies its own theme
    // when the element theme differs from the app theme (Studio's theme switch, a themed subtree),
    // which drops the configured series/axes, so re-assign them after it ran.
    private void OnThemeChanged(object? sender, EventArgs e) => DispatcherQueue.TryEnqueue(() => Redraw(this));

    private static void Redraw(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is CartesianChart chart)
            {
                var (series, xAxes, yAxes) = (chart.Series, chart.XAxes, chart.YAxes);
                chart.Series = [];
                chart.XAxes = [];
                chart.YAxes = [];
                (chart.Series, chart.XAxes, chart.YAxes) = (series, xAxes, yAxes);
                chart.CoreChart.Update(new ChartUpdateParams { IsAutomaticUpdate = false, Throttling = false });
            }
            else
            {
                Redraw(child);
            }
        }
    }
}
