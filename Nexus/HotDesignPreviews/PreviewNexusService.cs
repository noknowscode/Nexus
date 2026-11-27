using Nexus.Services;

namespace Nexus.HotDesignPreviews;

/// <summary>The feed state a page preview forces.</summary>
public enum PreviewState { Loading, Empty, Error }

/// <summary>
/// Preview-only service: every call stays pending (Loading), returns nothing (Empty)
/// or throws (Error), so each FeedView shows that template in Hot Design.
/// </summary>
internal sealed class PreviewNexusService(PreviewState state) : INexusService
{
    private ValueTask<T> Answer<T>(T empty, CancellationToken ct) => state switch
    {
        PreviewState.Loading => new(Pending<T>(ct)),
        PreviewState.Error => ValueTask.FromException<T>(new InvalidOperationException("Preview: the service is unavailable.")),
        _ => ValueTask.FromResult(empty),
    };

    private static async Task<T> Pending<T>(CancellationToken ct)
    {
        await Task.Delay(Timeout.Infinite, ct);
        throw new OperationCanceledException(ct);
    }

    private ValueTask<IImmutableList<T>> List<T>(CancellationToken ct) => Answer<IImmutableList<T>>(ImmutableList<T>.Empty, ct);

    public ValueTask<DashboardMetrics> GetDashboardMetricsAsync(CancellationToken ct) => Answer<DashboardMetrics>(default!, ct);
    public ValueTask<AnalyticsMetrics> GetAnalyticsMetricsAsync(CancellationToken ct) => Answer<AnalyticsMetrics>(default!, ct);
    public ValueTask<IImmutableList<ProductionLine>> GetProductionLinesAsync(CancellationToken ct) => List<ProductionLine>(ct);
    public ValueTask<IImmutableList<Batch>> GetBatchQueueAsync(CancellationToken ct) => List<Batch>(ct);
    public ValueTask<ShiftProgress> GetShiftProgressAsync(CancellationToken ct) => Answer<ShiftProgress>(default!, ct);
    public ValueTask<IImmutableList<Material>> GetMaterialsAsync(CancellationToken ct) => List<Material>(ct);
    public ValueTask<IImmutableList<Equipment>> GetEquipmentAsync(CancellationToken ct) => List<Equipment>(ct);
    public ValueTask<IImmutableList<WorkOrder>> GetWorkOrdersAsync(CancellationToken ct) => List<WorkOrder>(ct);
    public ValueTask<IImmutableList<SparePart>> GetSparePartsAsync(CancellationToken ct) => List<SparePart>(ct);
    public ValueTask<IImmutableList<Alert>> GetRecentAlertsAsync(CancellationToken ct, int limit = 10) => List<Alert>(ct);
    public ValueTask<SystemSettings> GetSettingsAsync(CancellationToken ct) => Answer<SystemSettings>(default!, ct);
    public ValueTask<IImmutableList<User>> GetUsersAsync(CancellationToken ct) => List<User>(ct);
    public ValueTask<NetworkConfig> GetNetworkConfigAsync(CancellationToken ct) => Answer<NetworkConfig>(default!, ct);
    public ValueTask<ConnectionReport> GetConnectionReportAsync(CancellationToken ct) => Answer<ConnectionReport>(default!, ct);

    // Actions answer the same way as reads, so a button clicked in a preview shows the same state.
    public ValueTask<Batch> AddBatchAsync(string productName, int quantity, BatchPriority priority, CancellationToken ct) => Answer<Batch>(default!, ct);
    public ValueTask<ProductionLine> ToggleLineAsync(string lineId, CancellationToken ct) => Answer<ProductionLine>(default!, ct);
    public ValueTask<RestockResult<Material>> RestockMaterialsAsync(CancellationToken ct) => Answer(new RestockResult<Material>(ImmutableList<Material>.Empty, null, 0), ct);
    public ValueTask<WorkOrder> AddWorkOrderAsync(string equipmentId, WorkOrderType type, int daysFromNow, string technicianName, CancellationToken ct) => Answer<WorkOrder>(default!, ct);
    public ValueTask<IImmutableList<WorkOrder>> ScheduleServiceAsync(CancellationToken ct) => List<WorkOrder>(ct);
    public ValueTask<RestockResult<SparePart>> RestockSparePartsAsync(CancellationToken ct) => Answer(new RestockResult<SparePart>(ImmutableList<SparePart>.Empty, null, 0), ct);
    public ValueTask<bool> UpdateSettingsAsync(Func<SystemSettings, SystemSettings> change, CancellationToken ct) => Answer(false, ct);
    public async ValueTask SaveNetworkConfigAsync(NetworkConfig config, CancellationToken ct) => await Answer(true, ct);
    public ValueTask<ConnectionReport> TestConnectionAsync(CancellationToken ct) => Answer<ConnectionReport>(default!, ct);
    public ValueTask<User> SaveUserAsync(User user, CancellationToken ct) => Answer(user, ct);
}
