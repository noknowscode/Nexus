using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Settings: Error", typeof(SettingsPage))]
public sealed partial class SettingsPageErrorPreview : Preview
{
    public SettingsPageErrorPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new SettingsViewModel(new PreviewNexusService(PreviewState.Error), new WeakReferenceMessenger());
}
