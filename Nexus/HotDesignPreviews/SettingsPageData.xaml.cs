using CommunityToolkit.Mvvm.Messaging;
using Nexus.Presentation;
using Nexus.Services;
using Uno.UI.HotDesign;

namespace Nexus.HotDesignPreviews;

[Preview("Settings: Data", typeof(SettingsPage))]
public sealed partial class SettingsPageDataPreview : Preview
{
    public SettingsPageDataPreview() => this.InitializeComponent();

    protected override object? LoadDataContext()
    {
        var messenger = new WeakReferenceMessenger();
        return new SettingsViewModel(new MockNexusService(messenger), messenger);
    }
}
