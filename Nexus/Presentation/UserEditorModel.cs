using System.Net.Mail;
using Nexus.Services;

namespace Nexus.Presentation;

/// <summary>
/// Add / edit user dialog (route "UserEditor", data = the <see cref="User"/>; an empty Id means a new user).
/// Opened by + ADD USER and by each row's EDIT button on the Settings page.
/// </summary>
public partial record UserEditorModel(INexusService Nexus, User Entity)
{
    public string Title => string.IsNullOrEmpty(Entity.Id) ? "ADD USER" : $"EDIT USER {Entity.Id}";

    public IState<string> Name => State.Value(this, () => Entity.Name);

    public IState<string> Email => State.Value(this, () => Entity.Email);

    public IState<UserRole> Role => State.Value(this, () => Entity.Role);

    public IImmutableList<UserRole> Roles { get; } = [.. Enum.GetValues<UserRole>()];

    public IState<bool> IsActive => State.Value(this, () => Entity.Status == UserStatus.Active);

    public IFeed<string> Error => Feed.Combine(Name, Email).Select(f => Validate(f.Item1, f.Item2) ?? string.Empty);

    public IFeed<bool> CanSave => Feed.Combine(Name, Email).Select(f => Validate(f.Item1, f.Item2) is null);

    /// <summary>SAVE: creates or updates the user (the dialog closes on its primary button).</summary>
    public async ValueTask Save(CancellationToken ct)
    {
        var (name, email, role, isActive) = (await Name, await Email, await Role, await IsActive);
        if (Validate(name, email) is null)
        {
            await Nexus.SaveUserAsync(Entity with
            {
                Name = name!.Trim(),
                Email = email!.Trim(),
                Role = role,
                Status = isActive ? UserStatus.Active : UserStatus.Inactive,
            }, ct);
        }
    }

    internal static string? Validate(string? name, string? email) =>
        string.IsNullOrWhiteSpace(name) || name.Trim().Length < 2 ? "Enter the user's name."
        : !MailAddress.TryCreate(email?.Trim(), out var address) || address.Address != email!.Trim() || !address.Host.Contains('.') ? "Enter a valid email address."
        : null;
}
