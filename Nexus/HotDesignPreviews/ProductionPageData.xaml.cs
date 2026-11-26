using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Production: Data", typeof(ProductionPage))]
public sealed partial class ProductionPageDataPreview : Preview
{
    public ProductionPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new ProductionViewModel(new MockNexusService());
}
