using System.Globalization;
using Nexus.Services;

namespace Nexus.Presentation;

/// <summary>New batch dialog (route "NewBatch", opened by + NEW BATCH on the Production page).</summary>
public partial record NewBatchModel(INexusService Nexus)
{
    public IState<string> ProductName => State.Value(this, () => string.Empty);

    public IState<string> Quantity => State.Value(this, () => "500");

    public IState<BatchPriority> Priority => State.Value(this, () => BatchPriority.Normal);

    public IImmutableList<BatchPriority> Priorities { get; } = [.. Enum.GetValues<BatchPriority>()];

    /// <summary>Validation message as typed ("" when the batch can be queued).</summary>
    public IFeed<string> Error => Feed.Combine(ProductName, Quantity).Select(f => Validate(f.Item1, f.Item2) ?? string.Empty);

    public IFeed<bool> CanSave => Feed.Combine(ProductName, Quantity).Select(f => Validate(f.Item1, f.Item2) is null);

    /// <summary>QUEUE BATCH: adds the batch to the queue (the dialog closes on its primary button).</summary>
    public async ValueTask Save(CancellationToken ct)
    {
        var (productName, quantity, priority) = (await ProductName, await Quantity, await Priority);
        if (Validate(productName, quantity) is null)
        {
            await Nexus.AddBatchAsync(productName!, int.Parse(quantity!, CultureInfo.InvariantCulture), priority, ct);
        }
    }

    internal static string? Validate(string? productName, string? quantity) =>
        string.IsNullOrWhiteSpace(productName) || productName.Trim().Length < 3 ? "Enter a product name (3 characters or more)."
        : !int.TryParse(quantity, NumberStyles.None, CultureInfo.InvariantCulture, out var q) || q is < 1 or > 100_000 ? "Quantity must be a whole number from 1 to 100,000."
        : null;
}
