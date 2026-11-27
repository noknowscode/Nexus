using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Overview: Loading", typeof(OverviewPage))]
public sealed partial class OverviewPageLoadingPreview : Preview
{
    public OverviewPageLoadingPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new OverviewViewModel(new PreviewNexusService(PreviewState.Loading), new WeakReferenceMessenger());
}
