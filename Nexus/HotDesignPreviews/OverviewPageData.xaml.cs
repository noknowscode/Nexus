using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Overview: Data", typeof(OverviewPage))]
public sealed partial class OverviewPageDataPreview : Preview
{
    public OverviewPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new OverviewViewModel(new MockNexusService());
}
