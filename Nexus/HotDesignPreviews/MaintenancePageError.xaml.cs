using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Maintenance: Error", typeof(MaintenancePage))]
public sealed partial class MaintenancePageErrorPreview : Preview
{
    public MaintenancePageErrorPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new MaintenanceViewModel(new PreviewNexusService(PreviewState.Error), new WeakReferenceMessenger());
}
