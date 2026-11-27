using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Overview: Empty", typeof(OverviewPage))]
public sealed partial class OverviewPageEmptyPreview : Preview
{
    public OverviewPageEmptyPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new OverviewViewModel(new PreviewNexusService(PreviewState.Empty), new WeakReferenceMessenger());
}
