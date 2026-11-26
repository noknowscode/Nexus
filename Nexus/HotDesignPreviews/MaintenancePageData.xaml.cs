using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Maintenance: Data", typeof(MaintenancePage))]
public sealed partial class MaintenancePageDataPreview : Preview
{
    public MaintenancePageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new MaintenanceViewModel(new MockNexusService());
}
