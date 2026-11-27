using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Maintenance: Loading", typeof(MaintenancePage))]
public sealed partial class MaintenancePageLoadingPreview : Preview
{
    public MaintenancePageLoadingPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new MaintenanceViewModel(new PreviewNexusService(PreviewState.Loading), new WeakReferenceMessenger());
}
