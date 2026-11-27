using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Overview: Data", typeof(OverviewPage))]
public sealed partial class OverviewPageDataPreview : Preview
{
    public OverviewPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext()
    {
        var messenger = new WeakReferenceMessenger();
        return new OverviewViewModel(new MockNexusService(messenger), messenger);
    }
}
