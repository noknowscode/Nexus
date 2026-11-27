using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Settings: Loading", typeof(SettingsPage))]
public sealed partial class SettingsPageLoadingPreview : Preview
{
    public SettingsPageLoadingPreview() => this.InitializeComponent();

    protected override object? LoadDataContext() => new SettingsViewModel(new PreviewNexusService(PreviewState.Loading), new WeakReferenceMessenger());
}
