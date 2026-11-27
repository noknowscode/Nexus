using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Analytics: Empty", typeof(AnalyticsPage))]
public sealed partial class AnalyticsPageEmptyPreview : Preview
{
    public AnalyticsPageEmptyPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new AnalyticsViewModel(new PreviewNexusService(PreviewState.Empty), new WeakReferenceMessenger());
}
