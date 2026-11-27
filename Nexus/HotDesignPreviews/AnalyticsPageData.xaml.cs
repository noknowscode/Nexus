using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Analytics: Data", typeof(AnalyticsPage))]
public sealed partial class AnalyticsPageDataPreview : Preview
{
    public AnalyticsPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext()
    {
        var messenger = new WeakReferenceMessenger();
        return new AnalyticsViewModel(new MockNexusService(messenger), messenger);
    }
}
