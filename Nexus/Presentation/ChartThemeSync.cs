using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.SkiaSharpView.WinUI;

namespace Nexus.Presentation;

/// <summary>
/// Redraws a LiveCharts chart after it loads and after its theme changes (applied to every
/// <see cref="CartesianChart"/> by the implicit style in Styles/NexusTheme.xaml).
/// </summary>
/// <remarks>
/// LiveCharts 2.0.5 measures at most once per rendered canvas frame (Chart.IsRendering) and calls
/// Measure synchronously from ActualThemeChanged. When a chart's theme changes while it is being
/// loaded (Studio's theme switch, a Dark subtree in a Light app, a preview host) that early Measure
/// runs before the Series/XAxes/YAxes bindings arrive and uses up the frame; the update requested by
/// the bindings is then skipped and the chart stays on its empty default axes. So after load and
/// after each theme change the chart is updated again on later frames until its engine has measured
/// the bound axes and drawn the bound series; that update also repaints the paints NexusThemeColors
/// recoloured for the new theme.
/// </remarks>
public static class ChartThemeSync
{
    public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
        "IsEnabled", typeof(bool), typeof(ChartThemeSync), new PropertyMetadata(false, OnIsEnabledChanged));

    public static bool GetIsEnabled(DependencyObject element) => (bool)element.GetValue(IsEnabledProperty);

    public static void SetIsEnabled(DependencyObject element, bool value) => element.SetValue(IsEnabledProperty, value);

    private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not CartesianChart chart)
        {
            return;
        }

        chart.Loaded -= OnLoaded;
        chart.ActualThemeChanged -= OnActualThemeChanged;
        if ((bool)e.NewValue)
        {
            chart.Loaded += OnLoaded;
            chart.ActualThemeChanged += OnActualThemeChanged;
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e) => Redraw((CartesianChart)sender);

    private static void OnActualThemeChanged(FrameworkElement sender, object args) => Redraw((CartesianChart)sender);

    private static void Redraw(CartesianChart chart)
    {
        var attempts = 0;
        var timer = chart.DispatcherQueue.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(100);
        timer.Tick += (t, _) =>
        {
            if ((attempts > 0 && IsCurrent(chart)) || attempts++ > 20)
            {
                t.Stop();
                return;
            }
            chart.CoreChart?.Update(new ChartUpdateParams { IsAutomaticUpdate = false, Throttling = false });
        };
        timer.Start();
    }

    // True once the engine measured the bound axes and drew every bound series.
    private static bool IsCurrent(CartesianChart chart) =>
        chart.CoreChart is CartesianChartEngine engine
        && (chart.XAxes ?? []).All(axis => engine.XAxes.Contains(axis))
        && (chart.Series ?? []).All(series => engine.IsDrawn(series.SeriesId));
}
