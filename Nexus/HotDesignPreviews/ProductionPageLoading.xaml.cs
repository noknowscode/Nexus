using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Production: Loading", typeof(ProductionPage))]
public sealed partial class ProductionPageLoadingPreview : Preview
{
    public ProductionPageLoadingPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new ProductionViewModel(new PreviewNexusService(PreviewState.Loading), new WeakReferenceMessenger());
}
