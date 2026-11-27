namespace Nexus.Presentation;

/// <summary>Line details dialog (route "LineDetails", data = the line), opened by DETAILS on a line card.</summary>
public partial record LineDetailsModel(ProductionLine Line)
{
    public string Title => $"LINE {Line.Id} · {Line.Name.ToUpperInvariant()}";
}
