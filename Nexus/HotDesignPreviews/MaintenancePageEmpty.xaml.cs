using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Maintenance: Empty", typeof(MaintenancePage))]
public sealed partial class MaintenancePageEmptyPreview : Preview
{
    public MaintenancePageEmptyPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new MaintenanceViewModel(new PreviewNexusService(PreviewState.Empty), new WeakReferenceMessenger());
}
