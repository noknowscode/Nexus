using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Analytics: Error", typeof(AnalyticsPage))]
public sealed partial class AnalyticsPageErrorPreview : Preview
{
    public AnalyticsPageErrorPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new AnalyticsViewModel(new PreviewNexusService(PreviewState.Error), new WeakReferenceMessenger());
}
