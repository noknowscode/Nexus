using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Production: Error", typeof(ProductionPage))]
public sealed partial class ProductionPageErrorPreview : Preview
{
    public ProductionPageErrorPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new ProductionViewModel(new PreviewNexusService(PreviewState.Error), new WeakReferenceMessenger());
}
