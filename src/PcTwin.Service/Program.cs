using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PcTwin.Service.Probe;
using PcTwin.Service.Sensors;
using PcTwin.Service.Streaming;

if (args is ["probe"])
{
    using var reader = new LibreHardwareSensorReader(TimeProvider.System);
    ProbeReport.Write(Console.Out, reader.Read(), Environment.IsPrivilegedProcess);
    return;
}

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(options => options.ServiceName = "PcTwin Sensors");
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ISensorReader, LibreHardwareSensorReader>();
builder.Services.AddSingleton(new SnapshotStreamOptions());
builder.Services.AddHostedService<SnapshotStreamWorker>();
await builder.Build().RunAsync();
