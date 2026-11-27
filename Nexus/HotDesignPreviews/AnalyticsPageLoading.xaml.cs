using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Analytics: Loading", typeof(AnalyticsPage))]
public sealed partial class AnalyticsPageLoadingPreview : Preview
{
    public AnalyticsPageLoadingPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new AnalyticsViewModel(new PreviewNexusService(PreviewState.Loading), new WeakReferenceMessenger());
}
