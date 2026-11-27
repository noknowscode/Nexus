using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Maintenance: Data", typeof(MaintenancePage))]
public sealed partial class MaintenancePageDataPreview : Preview
{
    public MaintenancePageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext()
    {
        var messenger = new WeakReferenceMessenger();
        return new MaintenanceViewModel(new MockNexusService(messenger), messenger);
    }
}
