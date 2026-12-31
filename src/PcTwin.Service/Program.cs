using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PcTwin.Core.Settings;
using PcTwin.Core.Updates;
using PcTwin.Infrastructure;
using PcTwin.Infrastructure.History;
using PcTwin.Infrastructure.Settings;
using PcTwin.Infrastructure.Updates;
using PcTwin.Service.Games;
using PcTwin.Service.History;
using PcTwin.Service.Probe;
using PcTwin.Service.Sensors;
using PcTwin.Service.Settings;
using PcTwin.Service.Streaming;
using PcTwin.Service.Updates;

if (args is ["probe"])
{
    using var reader = new LibreHardwareSensorReader(TimeProvider.System);
    ProbeReport.Write(Console.Out, reader.Read(), Environment.IsPrivilegedProcess);
    return 0;
}

if (SetSettingCommand.TryParse(args) is { } command)
{
    return SettingsCommandLine.Run(command, DataPaths.Default, Console.Error);
}

if (UpdateCommand.Matches(args))
{
    using var http = GitHubHttp.CreateClient();
    var options = new UpdateInstallerOptions { PrepareFolder = () => DataFolderGuard.EnsureCreated(DataPaths.Default) };
    return await new UpdateInstaller(new ReleaseFeed(http), new InstallerDownload(http), options)
        .RunAsync(DataPaths.Default, AppVersion.Of(typeof(UpdateInstaller).Assembly), Console.Error);
}

if (args.Length > 0)
{
    Console.Error.WriteLine("Commandes : probe, set history on|off, set frame-rate on|off, update. Sans commande : lance le service.");
    return 2;
}

var builder = Host.CreateApplicationBuilder();
// Same name in installer/pc-twin.iss.
builder.Services.AddWindowsService(options => options.ServiceName = "PcTwin Sensors");
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ISensorReader>(services =>
{
    var time = services.GetRequiredService<TimeProvider>();
    return new SharedSensorReader(() => new LibreHardwareSensorReader(time), time);
});
builder.Services.AddSingleton<IFrameMeter, EtwFrameMeter>();
builder.Services.AddSingleton(new SnapshotStreamOptions());
builder.Services.AddHostedService<SnapshotStreamWorker>();
builder.Services.AddSingleton(DataPaths.Default);
builder.Services.AddSingleton<SettingsFile>();
builder.Services.AddSingleton<HistoryWriter>();
builder.Services.AddSingleton(new HistoryRecorderOptions
{
    PrepareFolder = () => DataFolderGuard.EnsureCreated(DataPaths.Default),
});
builder.Services.AddSingleton<HistoryRecorder>();
builder.Services.AddHostedService<HistoryRecorderWorker>();
await builder.Build().RunAsync();
return 0;
