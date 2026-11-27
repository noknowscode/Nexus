namespace Nexus.Models;

/// <summary>SCADA / database endpoints edited on the Settings page.</summary>
public partial record NetworkConfig(string ScadaAddress, int Port, string DatabaseServer);

/// <summary>Result of the last connection test against the saved <see cref="NetworkConfig"/>.</summary>
public partial record ConnectionReport(
    bool Connected,
    string Target,
    int LatencyMs,
    double UptimePercent,
    int PacketsLost,
    DateTime CheckedAt
)
{
    public string Summary => Connected ? $"Connected to {Target}" : $"No response from {Target}";
}
