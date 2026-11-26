using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using Windows.UI;

namespace Nexus.Presentation;

/// <summary>
/// Theme colours for code: converters and LiveCharts paints. Values come from the theme
/// dictionaries (Styles/NexusTheme.xaml, Styles/ColorPaletteOverride.xaml); the brushes and
/// paints handed out here are shared instances that are recoloured when the theme changes,
/// so bound UI and charts follow Light/Dark without rebinding.
/// </summary>
public static class NexusThemeColors
{
    private static readonly Dictionary<string, SolidColorBrush> Brushes = [];
    private static readonly List<(WeakReference<SolidColorPaint> Paint, string Key, byte? Alpha)> Paints = [];
    private static ElementTheme _theme = ElementTheme.Default;

    /// <summary>Raised after colours were updated for a new theme (charts redraw on it).</summary>
    public static event EventHandler? ThemeChanged;

    /// <summary>A shared brush for a theme colour key (e.g. "NexusSuccessColor").</summary>
    public static SolidColorBrush Brush(string colorKey)
    {
        if (!Brushes.TryGetValue(colorKey, out var brush))
        {
            brush = new SolidColorBrush(Resolve(colorKey));
            Brushes[colorKey] = brush;
        }
        return brush;
    }

    /// <summary>A LiveCharts paint for a theme colour key, recoloured on theme change.</summary>
    public static SolidColorPaint Paint(string colorKey, float strokeThickness = 0, byte? alpha = null)
    {
        var paint = new SolidColorPaint(ToSk(Resolve(colorKey), alpha));
        if (strokeThickness > 0)
        {
            paint.StrokeThickness = strokeThickness;
        }
        Paints.Add((new WeakReference<SolidColorPaint>(paint), colorKey, alpha));
        return paint;
    }

    /// <summary>Keeps colours in step with <paramref name="element"/>'s actual theme.</summary>
    public static void Track(FrameworkElement element)
    {
        element.Loaded += (_, _) => Apply(element.ActualTheme);
        element.ActualThemeChanged += (_, _) => Apply(element.ActualTheme);
    }

    private static void Apply(ElementTheme theme)
    {
        if (theme == CurrentTheme)
        {
            return;
        }
        _theme = theme;

        foreach (var (key, brush) in Brushes)
        {
            brush.Color = Resolve(key);
        }

        Paints.RemoveAll(p => !p.Paint.TryGetTarget(out _));
        foreach (var (weak, key, alpha) in Paints)
        {
            if (weak.TryGetTarget(out var paint))
            {
                paint.Color = ToSk(Resolve(key), alpha);
            }
        }

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    private static ElementTheme CurrentTheme => _theme != ElementTheme.Default
        ? _theme
        : Application.Current.RequestedTheme == ApplicationTheme.Light ? ElementTheme.Light : ElementTheme.Dark;

    private static Color Resolve(string key)
    {
        string[] themeKeys = CurrentTheme == ElementTheme.Light ? ["Light"] : ["Dark", "Default"];
        return Find(Application.Current.Resources, key, themeKeys) switch
        {
            Color c => c,
            SolidColorBrush b => b.Color,
            _ => Microsoft.UI.Colors.Magenta,
        };
    }

    // Walks the app dictionaries the way a {ThemeResource} lookup does, but for an explicit theme.
    private static object? Find(ResourceDictionary dictionary, string key, string[] themeKeys)
    {
        foreach (var themeKey in themeKeys)
        {
            if (dictionary.ThemeDictionaries.TryGetValue(themeKey, out var theme)
                && theme is ResourceDictionary themed
                && themed.TryGetValue(key, out var themedValue))
            {
                return themedValue;
            }
        }

        for (var i = dictionary.MergedDictionaries.Count - 1; i >= 0; i--)
        {
            if (Find(dictionary.MergedDictionaries[i], key, themeKeys) is { } found)
            {
                return found;
            }
        }

        // Own entries last: on a dictionary with merged children, TryGetValue may answer for the active theme.
        return dictionary.TryGetValue(key, out var value) ? value : null;
    }

    private static SKColor ToSk(Color c, byte? alpha) => new(c.R, c.G, c.B, alpha ?? c.A);
}
