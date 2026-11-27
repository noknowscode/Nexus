using CommunityToolkit.Mvvm.Messaging;
using Uno.Extensions.Reactive.Messaging;

namespace Nexus.Services;

/// <summary>
/// In-memory plant: data starts from the seed below and operator actions (new batch, line start/stop,
/// restock, work orders, settings, users) change it for the rest of the session. Every change is
/// broadcast as an <see cref="EntityMessage{T}"/> so all pages observing that entity update.
/// </summary>
public class MockNexusService(IMessenger messenger) : INexusService
{
    private readonly Random _random = new();
    private readonly Lock _gate = new();

    private ImmutableList<ProductionLine> _lines = SeedLines();
    private ImmutableList<Batch> _batches = SeedBatches();
    private ImmutableList<Material> _materials = SeedMaterials();
    private ImmutableList<Equipment> _equipment = SeedEquipment();
    private ImmutableList<WorkOrder> _workOrders = SeedWorkOrders();
    private ImmutableList<SparePart> _spareParts = SeedSpareParts();
    private ImmutableList<User> _users = SeedUsers();
    private SystemSettings _settings = new(
        AutoBackup: true,
        EmailAlerts: true,
        SoundAlerts: false,
        DataRetention: "90 days",
        TemperatureUnit: "Celsius",
        RefreshRate: 5,
        TemperatureThresholdHigh: 85.0,
        TemperatureThresholdLow: 15.0,
        PressureThresholdHigh: 6.0,
        PressureThresholdLow: 2.0);
    private NetworkConfig _network = new("192.168.1.100", 502, "db.nexus.local");
    private ConnectionReport _connection = new(true, "192.168.1.100:502", 12, 99.9, 0, DateTime.Now.AddMinutes(-5));
    private int _batchSeq = 4, _orderSeq = 4, _userSeq = 4, _purchaseSeq = 1000;

    // ---------- Dashboard ----------

    public ValueTask<DashboardMetrics> GetDashboardMetricsAsync(CancellationToken ct)
    {
        var metrics = new DashboardMetrics(
            Throughput: 847.2 + (_random.NextDouble() - 0.5) * 4,
            ThroughputTrend: 2.4,
            Efficiency: 94.7 + (_random.NextDouble() - 0.5),
            EfficiencyTrend: 0.8,
            Uptime: 99.2 + (_random.NextDouble() * 0.2 - 0.1),
            UptimeTrend: -0.1,
            EnergyConsumption: 1.24 + (_random.NextDouble() - 0.5) * 0.04,
            EnergyTrend: -3.2
        );
        return ValueTask.FromResult(metrics);
    }

    public ValueTask<AnalyticsMetrics> GetAnalyticsMetricsAsync(CancellationToken ct)
    {
        var metrics = new AnalyticsMetrics(
            OEE: 87.3,
            OEETrend: 2.1,
            MTBF: 847,
            MTBFTrend: 5.2,
            MTTR: 2.4,
            MTTRTrend: -12.5,
            FPY: 98.7,
            FPYTrend: 0.3
        );
        return ValueTask.FromResult(metrics);
    }

    // ---------- Production ----------

    public ValueTask<IImmutableList<ProductionLine>> GetProductionLinesAsync(CancellationToken ct)
        => List(_lines);

    public ValueTask<IImmutableList<Batch>> GetBatchQueueAsync(CancellationToken ct)
        => List(_batches);

    public ValueTask<ShiftProgress> GetShiftProgressAsync(CancellationToken ct)
    {
        var now = DateTime.Now;
        var shiftStart = new DateTime(now.Year, now.Month, now.Day, 6, 0, 0);
        var shiftEnd = shiftStart.AddHours(8);
        var elapsed = (now - shiftStart).TotalHours;
        var progress = Math.Clamp(elapsed / 8.0 * 100, 0, 100);

        var shift = new ShiftProgress(
            ShiftName: "Day Shift A",
            StartTime: shiftStart,
            EndTime: shiftEnd,
            ProgressPercent: progress,
            UnitsProduced: (int)(2400 * progress / 100),
            TargetUnits: 2400
        );
        return ValueTask.FromResult(shift);
    }

    public ValueTask<IImmutableList<Material>> GetMaterialsAsync(CancellationToken ct)
        => List(_materials);

    public ValueTask<Batch> AddBatchAsync(string productName, int quantity, BatchPriority priority, CancellationToken ct)
    {
        Batch batch;
        lock (_gate)
        {
            // Rough line rate of 400 units/hour drives the ETA.
            batch = new Batch($"B-2024-{++_batchSeq:000}", productName.Trim(), quantity, priority,
                DateTime.Now.AddHours(Math.Max(1, quantity / 400.0)));
            _batches = _batches.Add(batch);
        }
        return Created(batch);
    }

    public ValueTask<ProductionLine> ToggleLineAsync(string lineId, CancellationToken ct)
    {
        ProductionLine updated;
        lock (_gate)
        {
            var line = _lines.First(l => l.Id == lineId);
            updated = line.Status switch
            {
                LineStatus.Active => line with { Status = LineStatus.Standby, OutputPercent = 0 },
                LineStatus.Standby => line with { Status = LineStatus.Active, OutputPercent = 80 + _random.Next(0, 10) },
                _ => line with { Status = LineStatus.Standby, OutputPercent = 0 }, // released from maintenance
            };
            _lines = _lines.Replace(line, updated);
        }
        return Updated(updated);
    }

    public ValueTask<RestockResult<Material>> RestockMaterialsAsync(CancellationToken ct)
    {
        lock (_gate)
        {
            var low = _materials.Where(m => m.Status != StockStatus.InStock).ToList();
            if (low.Count == 0)
            {
                return ValueTask.FromResult(new RestockResult<Material>(_materials, null, 0));
            }
            foreach (var m in low)
            {
                _materials = _materials.Replace(m, m with { InStock = m.InStock + m.MinStock * 3, Status = StockStatus.InStock });
            }
            return ValueTask.FromResult(new RestockResult<Material>(_materials, $"PO-{++_purchaseSeq}", low.Count));
        }
    }

    // ---------- Maintenance ----------

    public ValueTask<IImmutableList<Equipment>> GetEquipmentAsync(CancellationToken ct)
        => List(_equipment);

    public ValueTask<IImmutableList<WorkOrder>> GetWorkOrdersAsync(CancellationToken ct)
        => List(_workOrders);

    public ValueTask<IImmutableList<SparePart>> GetSparePartsAsync(CancellationToken ct)
        => List(_spareParts);

    public ValueTask<WorkOrder> AddWorkOrderAsync(string equipmentId, WorkOrderType type, int daysFromNow, string technicianName, CancellationToken ct)
    {
        WorkOrder order;
        lock (_gate)
        {
            var equipment = _equipment.First(e => e.Id == equipmentId);
            order = NewOrder(equipment, type, DateTime.Now.AddDays(daysFromNow), technicianName.Trim());
        }
        return Created(order);
    }

    public ValueTask<IImmutableList<WorkOrder>> ScheduleServiceAsync(CancellationToken ct)
    {
        var created = new List<WorkOrder>();
        var serviced = new List<Equipment>();
        lock (_gate)
        {
            // Every machine under 90% health without an open order gets a preventive service in two days.
            var openFor = _workOrders.Where(o => o.Status is WorkOrderStatus.Scheduled or WorkOrderStatus.InProgress)
                .Select(o => o.EquipmentId).ToHashSet();
            foreach (var e in _equipment.Where(e => e.HealthPercent < 90 && !openFor.Contains(e.Id)))
            {
                var date = DateTime.Now.AddDays(2);
                created.Add(NewOrder(e, WorkOrderType.Preventive, date, "Unassigned"));
                var updated = e with { NextService = date };
                _equipment = _equipment.Replace(e, updated);
                serviced.Add(updated);
            }
        }
        created.ForEach(o => messenger.Send(new EntityMessage<WorkOrder>(EntityChange.Created, o)));
        serviced.ForEach(e => messenger.Send(new EntityMessage<Equipment>(EntityChange.Updated, e)));
        return ValueTask.FromResult<IImmutableList<WorkOrder>>(created.ToImmutableList());
    }

    public ValueTask<RestockResult<SparePart>> RestockSparePartsAsync(CancellationToken ct)
    {
        lock (_gate)
        {
            var low = _spareParts.Where(p => p.Status != StockStatus.InStock).ToList();
            if (low.Count == 0)
            {
                return ValueTask.FromResult(new RestockResult<SparePart>(_spareParts, null, 0));
            }
            foreach (var p in low)
            {
                _spareParts = _spareParts.Replace(p, p with { InStock = p.InStock + p.MinStock * 2, Status = StockStatus.InStock });
            }
            return ValueTask.FromResult(new RestockResult<SparePart>(_spareParts, $"PO-{++_purchaseSeq}", low.Count));
        }
    }

    private WorkOrder NewOrder(Equipment equipment, WorkOrderType type, DateTime date, string technician)
    {
        var order = new WorkOrder($"WO-{++_orderSeq:000}", equipment.Id, equipment.Name, type, date, "", technician, WorkOrderStatus.Scheduled);
        _workOrders = _workOrders.Add(order);
        return order;
    }

    // ---------- Alerts ----------

    public ValueTask<IImmutableList<Alert>> GetRecentAlertsAsync(CancellationToken ct, int limit = 10)
    {
        var alerts = new List<Alert>
        {
            new(DateTime.Now.AddMinutes(-2), AlertType.Info, "System backup completed successfully"),
            new(DateTime.Now.AddMinutes(-15), AlertType.Warning, "Material M002 stock below threshold"),
            new(DateTime.Now.AddMinutes(-32), AlertType.Critical, "Equipment EQ005 requires immediate attention"),
            new(DateTime.Now.AddMinutes(-45), AlertType.Info, "Shift handover initiated"),
            new(DateTime.Now.AddHours(-1), AlertType.Success, "Batch B-2024-001 completed ahead of schedule"),
            new(DateTime.Now.AddHours(-2), AlertType.Warning, "Temperature spike detected on Line A1"),
            new(DateTime.Now.AddHours(-3), AlertType.Info, "New work order WO-004 created"),
            new(DateTime.Now.AddHours(-4), AlertType.Info, "User admin@nexus.io logged in"),
            new(DateTime.Now.AddHours(-5), AlertType.Success, "Equipment EQ001 maintenance completed"),
            new(DateTime.Now.AddHours(-6), AlertType.Warning, "Network latency detected on subnet 10.0.2.x")
        };
        return ValueTask.FromResult<IImmutableList<Alert>>(alerts.Take(limit).ToImmutableList());
    }

    // ---------- Settings ----------

    public ValueTask<SystemSettings> GetSettingsAsync(CancellationToken ct)
        => ValueTask.FromResult(_settings);

    public ValueTask<bool> UpdateSettingsAsync(Func<SystemSettings, SystemSettings> change, CancellationToken ct)
    {
        lock (_gate)
        {
            var updated = change(_settings);
            var changed = updated != _settings;
            _settings = updated;
            return ValueTask.FromResult(changed);
        }
    }

    public ValueTask<NetworkConfig> GetNetworkConfigAsync(CancellationToken ct)
        => ValueTask.FromResult(_network);

    public ValueTask SaveNetworkConfigAsync(NetworkConfig config, CancellationToken ct)
    {
        _network = config;
        return ValueTask.CompletedTask;
    }

    public ValueTask<ConnectionReport> GetConnectionReportAsync(CancellationToken ct)
        => ValueTask.FromResult(_connection);

    public async ValueTask<ConnectionReport> TestConnectionAsync(CancellationToken ct)
    {
        // Simulated round trip to the saved SCADA endpoint.
        await Task.Delay(400, ct);
        var target = $"{_network.ScadaAddress}:{_network.Port}";
        var reachable = !_network.ScadaAddress.EndsWith(".0", StringComparison.Ordinal);
        _connection = new ConnectionReport(
            reachable,
            target,
            reachable ? 8 + _random.Next(0, 12) : 0,
            reachable ? 99.9 : 0,
            reachable ? 0 : 4,
            DateTime.Now);
        return _connection;
    }

    public ValueTask<IImmutableList<User>> GetUsersAsync(CancellationToken ct)
        => List(_users);

    public ValueTask<User> SaveUserAsync(User user, CancellationToken ct)
    {
        lock (_gate)
        {
            var existing = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existing is null)
            {
                var created = user with { Id = $"U{++_userSeq:000}", LastAccess = DateTime.Now };
                _users = _users.Add(created);
                messenger.Send(new EntityMessage<User>(EntityChange.Created, created));
                return ValueTask.FromResult(created);
            }

            _users = _users.Replace(existing, user);
        }
        return Updated(user);
    }

    // ---------- helpers ----------

    private static ValueTask<IImmutableList<T>> List<T>(ImmutableList<T> items) => ValueTask.FromResult<IImmutableList<T>>(items);

    private ValueTask<T> Created<T>(T entity)
    {
        messenger.Send(new EntityMessage<T>(EntityChange.Created, entity));
        return ValueTask.FromResult(entity);
    }

    private ValueTask<T> Updated<T>(T entity)
    {
        messenger.Send(new EntityMessage<T>(EntityChange.Updated, entity));
        return ValueTask.FromResult(entity);
    }

    // ---------- seed ----------

    private static ImmutableList<ProductionLine> SeedLines() =>
    [
        new("A1", "Assembly Line A1", LineStatus.Active, 87, 72.4, 4.2),
        new("A2", "Assembly Line A2", LineStatus.Active, 92, 71.8, 4.1),
        new("B1", "Processing Unit B1", LineStatus.Standby, 0, 45.2, 2.8),
        new("C1", "Packaging Line C1", LineStatus.Active, 78, 68.5, 3.9),
        new("C2", "Packaging Line C2", LineStatus.Maintenance, 0, 22.1, 0.0)
    ];

    private static ImmutableList<Batch> SeedBatches() =>
    [
        new("B-2024-001", "Widget Assembly Kit", 1500, BatchPriority.High, DateTime.Now.AddHours(2)),
        new("B-2024-002", "Sensor Module Pack", 800, BatchPriority.Normal, DateTime.Now.AddHours(4)),
        new("B-2024-003", "Control Unit Set", 2000, BatchPriority.Critical, DateTime.Now.AddHours(1)),
        new("B-2024-004", "Housing Components", 1200, BatchPriority.Low, DateTime.Now.AddHours(6))
    ];

    private static ImmutableList<Material> SeedMaterials() =>
    [
        new("M001", "Steel Plates", 2450, 500, "units", StockStatus.InStock),
        new("M002", "Copper Wire", 180, 200, "meters", StockStatus.LowStock),
        new("M003", "Plastic Pellets", 5200, 1000, "kg", StockStatus.InStock),
        new("M004", "Lubricant Oil", 45, 50, "liters", StockStatus.LowStock),
        new("M005", "Electronic Components", 890, 300, "units", StockStatus.InStock)
    ];

    private static ImmutableList<Equipment> SeedEquipment() =>
    [
        new("EQ001", "CNC Mill #1", 94, DateTime.Now.AddDays(15), 4520),
        new("EQ002", "CNC Mill #2", 87, DateTime.Now.AddDays(8), 3890),
        new("EQ003", "Robot Arm R-05", 72, DateTime.Now.AddDays(3), 6240),
        new("EQ004", "Robot Arm R-07", 91, DateTime.Now.AddDays(22), 5180),
        new("EQ005", "Conveyor Belt A2", 68, DateTime.Now.AddDays(1), 8920),
        new("EQ006", "Hydraulic Press #1", 85, DateTime.Now.AddDays(12), 3450),
        new("EQ007", "Packaging Station P1", 96, DateTime.Now.AddDays(30), 2100),
        new("EQ008", "Quality Scanner QS-1", 78, DateTime.Now.AddDays(5), 4680)
    ];

    private static ImmutableList<WorkOrder> SeedWorkOrders() =>
    [
        new("WO-001", "EQ003", "Robot Arm R-05", WorkOrderType.Preventive, DateTime.Now.AddDays(3), "T001", "J. Martinez", WorkOrderStatus.Scheduled),
        new("WO-002", "EQ005", "Conveyor Belt A2", WorkOrderType.Corrective, DateTime.Now.AddDays(1), "T002", "S. Johnson", WorkOrderStatus.InProgress),
        new("WO-003", "EQ002", "CNC Mill #2", WorkOrderType.Preventive, DateTime.Now.AddDays(8), "T001", "J. Martinez", WorkOrderStatus.Scheduled),
        new("WO-004", "EQ008", "Quality Scanner QS-1", WorkOrderType.Emergency, DateTime.Now, "T003", "A. Williams", WorkOrderStatus.InProgress)
    ];

    private static ImmutableList<SparePart> SeedSpareParts() =>
    [
        new("SP001", "Drive Belt 50mm", 24, 10, StockStatus.InStock),
        new("SP002", "Ball Bearing 6205", 8, 15, StockStatus.LowStock),
        new("SP003", "Hydraulic Seal Kit", 12, 5, StockStatus.InStock),
        new("SP004", "Motor Brushes", 0, 8, StockStatus.OutOfStock),
        new("SP005", "Sensor Module SM-7", 18, 10, StockStatus.InStock)
    ];

    private static ImmutableList<User> SeedUsers() =>
    [
        new("U001", "Admin User", "admin@nexus.io", UserRole.Admin, DateTime.Now.AddMinutes(-30), UserStatus.Active),
        new("U002", "M. Chen", "m.chen@nexus.io", UserRole.Supervisor, DateTime.Now.AddHours(-2), UserStatus.Active),
        new("U003", "J. Santos", "j.santos@nexus.io", UserRole.Technician, DateTime.Now.AddHours(-4), UserStatus.Active),
        new("U004", "R. Kim", "r.kim@nexus.io", UserRole.Operator, DateTime.Now.AddDays(-1), UserStatus.Inactive)
    ];
}
