using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Settings: Empty", typeof(SettingsPage))]
public sealed partial class SettingsPageEmptyPreview : Preview
{
    public SettingsPageEmptyPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new SettingsViewModel(new PreviewNexusService(PreviewState.Empty), new WeakReferenceMessenger());
}
