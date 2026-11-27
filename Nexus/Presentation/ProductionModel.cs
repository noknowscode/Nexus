using CommunityToolkit.Mvvm.Messaging;
using Nexus.Services;
using Uno.Extensions.Reactive.Messaging;

namespace Nexus.Presentation;

/// <summary>
/// MVUX model for the Production page. Batches and lines follow the service's entity messages
/// (a batch added from the New batch dialog, a line started or stopped anywhere).
/// </summary>
public partial record ProductionModel(INexusService Nexus, IMessenger Messenger)
{
    public IListState<Batch> BatchQueue => ListState.Async(this, Nexus.GetBatchQueueAsync).Observe(Messenger, b => b.Id);

    public IFeed<ShiftProgress> Shift => Feed.Async(Nexus.GetShiftProgressAsync);

    public IListState<Material> Materials => ListState.Async(this, Nexus.GetMaterialsAsync);

    public IListState<ProductionLine> Lines => ListState.Async(this, Nexus.GetProductionLinesAsync).Observe(Messenger, l => l.Id);

    /// <summary>Outcome of the last REORDER, shown under the inventory list.</summary>
    public IState<string> InventoryStatus => State.Value(this, () => string.Empty);

    /// <summary>REORDER: restocks every low or out-of-stock material through one purchase order.</summary>
    public async ValueTask ReorderMaterials(CancellationToken ct)
    {
        var result = await Nexus.RestockMaterialsAsync(ct);
        await Materials.UpdateAsync(_ => result.Items, ct);
        await InventoryStatus.SetAsync(result.PurchaseOrder is null
            ? "All materials are above minimum stock."
            : $"{result.PurchaseOrder} received: {result.Restocked} materials restocked.", ct);
    }

    /// <summary>START / STOP / RELEASE on a line card.</summary>
    public async ValueTask ToggleLine(ProductionLine line, CancellationToken ct)
        => await Nexus.ToggleLineAsync(line.Id, ct);
}
