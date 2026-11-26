using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Analytics: Data", typeof(AnalyticsPage))]
public sealed partial class AnalyticsPageDataPreview : Preview
{
    public AnalyticsPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new AnalyticsViewModel(new MockNexusService());
}
