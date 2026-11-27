using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.Messaging;
using Nexus.Services;

namespace Nexus;

public partial class App : Application
{
    public App()
    {
        this.InitializeComponent();
    }

    protected Window? MainWindow { get; private set; }

    [SuppressMessage("Trimming", "IL2026:Members annotated with 'RequiresUnreferencedCodeAttribute' require dynamic access otherwise can break functionality when trimming application code", Justification = "Uno.Extensions APIs are used in a way that is safe for trimming in this template context.")]
    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var builder = this.CreateBuilder(args)
            // Region-based navigation for the Toolkit TabBar in MainPage.
            .UseToolkitNavigation()
            .Configure(host => host
#if DEBUG
                .UseEnvironment(Environments.Development)
#endif
                .UseLogging(configure: (context, logBuilder) =>
                {
                    logBuilder
                        .SetMinimumLevel(
                            context.HostingEnvironment.IsDevelopment() ?
                                LogLevel.Information :
                                LogLevel.Warning)
                        .CoreLogLevel(LogLevel.Warning);
                }, enableUnoLogging: true)
                .UseConfiguration(configure: configBuilder =>
                    configBuilder
                        .EmbeddedSource<App>()
                        .Section<AppConfig>()
                )
                .UseLocalization()
                .UseHttp((context, services) =>
                {
#if DEBUG
                    services.AddTransient<DelegatingHandler, DebugHttpHandler>();
#endif
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddSingleton<IMessenger, WeakReferenceMessenger>();
                    services.AddSingleton<INexusService, MockNexusService>();
                })
                // Pairs each MVUX Model with its generated ViewModel when a route resolves.
                .UseNavigation(ReactiveViewModelMappings.ViewModelMappings, RegisterRoutes)
            );
        MainWindow = builder.Window;
        ClipboardCsv.Initialize(Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread());

#if DEBUG
        MainWindow.UseStudio();
#endif
        MainWindow.SetWindowIcon();
        MainWindow.Title = "Nexus - Industrial Control System";

        await builder.NavigateAsync<Shell>();
    }

    // Routes:
    //   ""           -> Shell (bootstrap ContentControl, no UI of its own)
    //     "Main"     -> MainPage (chrome: header + tabs + footer + content region) [default]
    //       "Overview"    -> OverviewPage [default]
    //       "Production"  -> ProductionPage
    //       "Analytics"   -> AnalyticsPage
    //       "Maintenance" -> MaintenancePage
    //       "Settings"    -> SettingsPage
    //     "NewBatch", "NewWorkOrder", "UserEditor" (data: User), "LineDetails" (data: ProductionLine)
    //                     -> ContentDialogs
    private static void RegisterRoutes(IViewRegistry views, IRouteRegistry routes)
    {
        views.Register(
            // Shell is registered VM-only (no View pairing) per Uno.Extensions Navigation:
            // pairing Shell with ShellModel would prevent the nested IsDefault route from
            // firing on bootstrap, leaving the ShellContent empty.
            new ViewMap(ViewModel: typeof(ShellModel)),
            new ViewMap<MainPage, MainModel>(),
            new ViewMap<OverviewPage, OverviewModel>(),
            new ViewMap<ProductionPage, ProductionModel>(),
            new ViewMap<AnalyticsPage, AnalyticsModel>(),
            new ViewMap<MaintenancePage, MaintenanceModel>(),
            new ViewMap<SettingsPage, SettingsModel>(),
            new ViewMap<NewBatchDialog, NewBatchModel>(),
            new ViewMap<NewWorkOrderDialog, NewWorkOrderModel>(),
            new DataViewMap<UserEditorDialog, UserEditorModel, User>(),
            new DataViewMap<LineDetailsDialog, LineDetailsModel, ProductionLine>()
        );

        routes.Register(
            new RouteMap("", View: views.FindByViewModel<ShellModel>(),
                Nested:
                [
                    new RouteMap("Main", View: views.FindByViewModel<MainModel>(), IsDefault: true,
                        Nested:
                        [
                            new RouteMap("Overview", View: views.FindByViewModel<OverviewModel>(), IsDefault: true),
                            new RouteMap("Production", View: views.FindByViewModel<ProductionModel>()),
                            new RouteMap("Analytics", View: views.FindByViewModel<AnalyticsModel>()),
                            new RouteMap("Maintenance", View: views.FindByViewModel<MaintenanceModel>()),
                            new RouteMap("Settings", View: views.FindByViewModel<SettingsModel>())
                        ]),
                    // Dialogs, opened with the "!" qualifier (e.g. Navigation.Request="!NewBatch").
                    new RouteMap("NewBatch", View: views.FindByViewModel<NewBatchModel>()),
                    new RouteMap("NewWorkOrder", View: views.FindByViewModel<NewWorkOrderModel>()),
                    new RouteMap("UserEditor", View: views.FindByViewModel<UserEditorModel>()),
                    new RouteMap("LineDetails", View: views.FindByViewModel<LineDetailsModel>())
                ])
        );
    }
}
