using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Overview: Error", typeof(OverviewPage))]
public sealed partial class OverviewPageErrorPreview : Preview
{
    public OverviewPageErrorPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new OverviewViewModel(new PreviewNexusService(PreviewState.Error), new WeakReferenceMessenger());
}
