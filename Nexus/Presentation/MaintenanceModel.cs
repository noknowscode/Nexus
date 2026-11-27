using CommunityToolkit.Mvvm.Messaging;
using Nexus.Services;
using Uno.Extensions.Reactive.Messaging;

namespace Nexus.Presentation;

/// <summary>
/// MVUX model for the Maintenance page. Work orders and equipment follow the service's entity
/// messages (orders from the New work order dialog or SCHEDULE SERVICE).
/// </summary>
public partial record MaintenanceModel(INexusService Nexus, IMessenger Messenger)
{
    public IListState<WorkOrder> WorkOrders => ListState.Async(this, Nexus.GetWorkOrdersAsync).Observe(Messenger, o => o.Id);

    public IListState<SparePart> SpareParts => ListState.Async(this, Nexus.GetSparePartsAsync);

    public IListState<Equipment> Equipment => ListState.Async(this, Nexus.GetEquipmentAsync).Observe(Messenger, e => e.Id);

    /// <summary>Outcome of the last ORDER, shown under the spare parts list.</summary>
    public IState<string> PartsStatus => State.Value(this, () => string.Empty);

    /// <summary>Outcome of the last SCHEDULE SERVICE, shown under the equipment header.</summary>
    public IState<string> ServiceStatus => State.Value(this, () => string.Empty);

    /// <summary>ORDER: restocks every low or out-of-stock spare part through one purchase order.</summary>
    public async ValueTask OrderParts(CancellationToken ct)
    {
        var result = await Nexus.RestockSparePartsAsync(ct);
        await SpareParts.UpdateAsync(_ => result.Items, ct);
        await PartsStatus.SetAsync(result.PurchaseOrder is null
            ? "All spare parts are above minimum stock."
            : $"{result.PurchaseOrder} received: {result.Restocked} parts restocked.", ct);
    }

    /// <summary>SCHEDULE SERVICE: books a preventive order for every machine under 90% health without one.</summary>
    public async ValueTask ScheduleService(CancellationToken ct)
    {
        var created = await Nexus.ScheduleServiceAsync(ct);
        await ServiceStatus.SetAsync(created.Count == 0
            ? "Every machine under 90% health already has an open order."
            : $"Scheduled {string.Join(", ", created.Select(o => $"{o.Id} ({o.EquipmentName})"))}.", ct);
    }
}
