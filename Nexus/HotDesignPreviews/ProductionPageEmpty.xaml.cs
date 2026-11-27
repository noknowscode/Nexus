using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Production: Empty", typeof(ProductionPage))]
public sealed partial class ProductionPageEmptyPreview : Preview
{
    public ProductionPageEmptyPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new ProductionViewModel(new PreviewNexusService(PreviewState.Empty), new WeakReferenceMessenger());
}
