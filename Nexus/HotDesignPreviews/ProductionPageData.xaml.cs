using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Production: Data", typeof(ProductionPage))]
public sealed partial class ProductionPageDataPreview : Preview
{
    public ProductionPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext()
    {
        var messenger = new WeakReferenceMessenger();
        return new ProductionViewModel(new MockNexusService(messenger), messenger);
    }
}
