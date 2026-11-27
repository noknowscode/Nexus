using System.Globalization;
using Nexus.Services;

namespace Nexus.Presentation;

/// <summary>New work order dialog (route "NewWorkOrder", opened by + NEW ORDER on the Maintenance page).</summary>
public partial record NewWorkOrderModel(INexusService Nexus)
{
    public IListFeed<Equipment> EquipmentOptions => ListFeed.Async(Nexus.GetEquipmentAsync);

    public IState<string> EquipmentId => State.Value(this, () => string.Empty);

    public IState<WorkOrderType> Type => State.Value(this, () => WorkOrderType.Preventive);

    public IImmutableList<WorkOrderType> Types { get; } = [.. Enum.GetValues<WorkOrderType>()];

    public IState<string> DaysFromNow => State.Value(this, () => "1");

    public IState<string> Technician => State.Value(this, () => string.Empty);

    public IFeed<string> Error => Feed.Combine(EquipmentId, DaysFromNow, Technician)
        .Select(f => Validate(f.Item1, f.Item2, f.Item3) ?? string.Empty);

    public IFeed<bool> CanSave => Feed.Combine(EquipmentId, DaysFromNow, Technician)
        .Select(f => Validate(f.Item1, f.Item2, f.Item3) is null);

    /// <summary>CREATE ORDER: adds the work order (the dialog closes on its primary button).</summary>
    public async ValueTask Save(CancellationToken ct)
    {
        var (equipmentId, type, daysFromNow, technician) = (await EquipmentId, await Type, await DaysFromNow, await Technician);
        if (Validate(equipmentId, daysFromNow, technician) is null)
        {
            await Nexus.AddWorkOrderAsync(equipmentId!, type, int.Parse(daysFromNow!, CultureInfo.InvariantCulture), technician!, ct);
        }
    }

    internal static string? Validate(string? equipmentId, string? daysFromNow, string? technician) =>
        string.IsNullOrEmpty(equipmentId) ? "Pick the equipment to service."
        : !int.TryParse(daysFromNow, NumberStyles.None, CultureInfo.InvariantCulture, out var d) || d > 90 ? "Schedule it 0 to 90 days from today."
        : string.IsNullOrWhiteSpace(technician) || technician.Trim().Length < 2 ? "Enter the technician's name."
        : null;
}
