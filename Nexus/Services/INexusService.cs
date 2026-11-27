namespace Nexus.Services;

/// <summary>
/// Plant data and the operator actions on it. Mutations return the changed entities and also
/// broadcast them as MVUX <c>EntityMessage</c>s, so every page that observes the entity updates.
/// </summary>
public interface INexusService
{
    // Dashboard Metrics
    ValueTask<DashboardMetrics> GetDashboardMetricsAsync(CancellationToken ct);
    ValueTask<AnalyticsMetrics> GetAnalyticsMetricsAsync(CancellationToken ct);

    // Production
    ValueTask<IImmutableList<ProductionLine>> GetProductionLinesAsync(CancellationToken ct);
    ValueTask<IImmutableList<Batch>> GetBatchQueueAsync(CancellationToken ct);
    ValueTask<ShiftProgress> GetShiftProgressAsync(CancellationToken ct);
    ValueTask<IImmutableList<Material>> GetMaterialsAsync(CancellationToken ct);
    ValueTask<Batch> AddBatchAsync(string productName, int quantity, BatchPriority priority, CancellationToken ct);
    ValueTask<ProductionLine> ToggleLineAsync(string lineId, CancellationToken ct);
    ValueTask<RestockResult<Material>> RestockMaterialsAsync(CancellationToken ct);

    // Maintenance
    ValueTask<IImmutableList<Equipment>> GetEquipmentAsync(CancellationToken ct);
    ValueTask<IImmutableList<WorkOrder>> GetWorkOrdersAsync(CancellationToken ct);
    ValueTask<IImmutableList<SparePart>> GetSparePartsAsync(CancellationToken ct);
    ValueTask<WorkOrder> AddWorkOrderAsync(string equipmentId, WorkOrderType type, int daysFromNow, string technicianName, CancellationToken ct);
    ValueTask<IImmutableList<WorkOrder>> ScheduleServiceAsync(CancellationToken ct);
    ValueTask<RestockResult<SparePart>> RestockSparePartsAsync(CancellationToken ct);

    // Alerts
    ValueTask<IImmutableList<Alert>> GetRecentAlertsAsync(CancellationToken ct, int limit = 10);

    // Settings
    ValueTask<SystemSettings> GetSettingsAsync(CancellationToken ct);
    ValueTask<bool> UpdateSettingsAsync(Func<SystemSettings, SystemSettings> change, CancellationToken ct);
    ValueTask<NetworkConfig> GetNetworkConfigAsync(CancellationToken ct);
    ValueTask SaveNetworkConfigAsync(NetworkConfig config, CancellationToken ct);
    ValueTask<ConnectionReport> GetConnectionReportAsync(CancellationToken ct);
    ValueTask<ConnectionReport> TestConnectionAsync(CancellationToken ct);
    ValueTask<IImmutableList<User>> GetUsersAsync(CancellationToken ct);
    ValueTask<User> SaveUserAsync(User user, CancellationToken ct);
}

/// <summary>What a restock did: the full updated list, and the purchase order that was raised (null when nothing was low).</summary>
public sealed record RestockResult<T>(IImmutableList<T> Items, string? PurchaseOrder, int Restocked);
