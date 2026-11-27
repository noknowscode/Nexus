using System.Globalization;
using System.Net;
using CommunityToolkit.Mvvm.Messaging;
using Nexus.Services;
using Uno.Extensions.Reactive.Messaging;

namespace Nexus.Presentation;

/// <summary>
/// MVUX model for the Settings page: preference toggles save as they change, the network form
/// validates and saves on APPLY, TEST runs a connection test, and users follow the user dialog.
/// </summary>
public partial record SettingsModel(INexusService Nexus, IMessenger Messenger)
{
    public IFeed<SystemSettings> Settings => Feed.Async(Nexus.GetSettingsAsync);

    public IState<bool> AutoBackup => State.Async(this, async ct => (await Nexus.GetSettingsAsync(ct)).AutoBackup)
        .ForEach((value, ct) => SaveSetting(s => s with { AutoBackup = value }, ct));

    public IState<bool> EmailAlerts => State.Async(this, async ct => (await Nexus.GetSettingsAsync(ct)).EmailAlerts)
        .ForEach((value, ct) => SaveSetting(s => s with { EmailAlerts = value }, ct));

    public IState<bool> SoundAlerts => State.Async(this, async ct => (await Nexus.GetSettingsAsync(ct)).SoundAlerts)
        .ForEach((value, ct) => SaveSetting(s => s with { SoundAlerts = value }, ct));

    /// <summary>"Saved hh:mm:ss" after a preference toggle changed the stored settings.</summary>
    public IState<string> PreferencesStatus => State.Value(this, () => string.Empty);

    // ---- Network configuration form ----

    public IState<string> ScadaAddress => State.Async(this, async ct => (await Nexus.GetNetworkConfigAsync(ct)).ScadaAddress);

    public IState<string> Port => State.Async(this, async ct => (await Nexus.GetNetworkConfigAsync(ct)).Port.ToString(CultureInfo.InvariantCulture));

    public IState<string> DatabaseServer => State.Async(this, async ct => (await Nexus.GetNetworkConfigAsync(ct)).DatabaseServer);

    /// <summary>Validation message for the form as typed ("" when valid).</summary>
    public IFeed<string> NetworkError => Feed.Combine(ScadaAddress, Port, DatabaseServer)
        .Select(f => Validate(f.Item1, f.Item2, f.Item3) ?? string.Empty);

    /// <summary>Result of the last APPLY.</summary>
    public IState<string> NetworkStatus => State.Value(this, () => string.Empty);

    public IState<ConnectionReport> Connection => State.Async(this, Nexus.GetConnectionReportAsync);

    /// <summary>APPLY: validates and saves the network configuration.</summary>
    public async ValueTask ApplyNetwork(CancellationToken ct)
    {
        var (scadaAddress, port, databaseServer) = (await ScadaAddress, await Port, await DatabaseServer);
        if (Validate(scadaAddress, port, databaseServer) is { } error)
        {
            // The live validation message already says what is wrong; drop any earlier "Saved" line.
            await NetworkStatus.SetAsync(string.Empty, ct);
            return;
        }

        await Nexus.SaveNetworkConfigAsync(new NetworkConfig(scadaAddress!.Trim(), int.Parse(port!, CultureInfo.InvariantCulture), databaseServer!.Trim()), ct);
        await NetworkStatus.SetAsync($"Saved {DateTime.Now:HH:mm:ss}. Run TEST to check the new endpoint.", ct);
    }

    /// <summary>TEST: runs a connection test against the saved endpoint.</summary>
    public async ValueTask TestConnection(CancellationToken ct)
    {
        var report = await Nexus.TestConnectionAsync(ct);
        await Connection.UpdateAsync(_ => report, ct);
    }

    // ---- Users ----

    public IListState<User> Users => ListState.Async(this, Nexus.GetUsersAsync).Observe(Messenger, u => u.Id);

    /// <summary>Data for + ADD USER: an unsaved user the dialog fills in.</summary>
    public User BlankUser => new(string.Empty, string.Empty, string.Empty, UserRole.Operator, DateTime.Now, UserStatus.Active);

    private async ValueTask SaveSetting(Func<SystemSettings, SystemSettings> change, CancellationToken ct)
    {
        if (await Nexus.UpdateSettingsAsync(change, ct))
        {
            await PreferencesStatus.SetAsync($"Saved {DateTime.Now:HH:mm:ss}", ct);
        }
    }

    internal static string? Validate(string? scadaAddress, string? port, string? databaseServer)
    {
        if (!IPAddress.TryParse(scadaAddress?.Trim(), out var ip) || ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork
            || scadaAddress!.Trim().Count(c => c == '.') != 3)
        {
            return "SCADA server address must be an IPv4 address such as 192.168.1.100.";
        }
        if (!int.TryParse(port, NumberStyles.None, CultureInfo.InvariantCulture, out var p) || p is < 1 or > 65535)
        {
            return "Port must be a number from 1 to 65535.";
        }
        if (string.IsNullOrWhiteSpace(databaseServer) || databaseServer.Trim().Contains(' ')
            || Uri.CheckHostName(databaseServer.Trim()) == UriHostNameType.Unknown)
        {
            return "Database server must be a host name such as db.nexus.local.";
        }
        return null;
    }
}
