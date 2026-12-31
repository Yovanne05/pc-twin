using System.Runtime.InteropServices;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Session;
using Microsoft.Extensions.Logging;
using PcTwin.Core.Games;
using PcTwin.Core.Hardware;
using PcTwin.Infrastructure.Settings;

namespace PcTwin.Service.Games;

/// <summary>
/// Counts the images that DirectX programs show, by listening to the event tracing of Windows, as PresentMon does.
/// Nothing is injected in the game, and its memory is never read (ADR-0009).
/// </summary>
internal sealed partial class EtwFrameMeter(SettingsFile settings, ILogger<EtwFrameMeter> logger) : IFrameMeter, IDisposable
{
    private const string SessionName = "PcTwin-Frames";
    private const ulong PresentKeyword = 2;

    private static readonly Guid _dxgi = new("CA11C036-0102-4A2D-A6AD-F03CFED5D3C9");
    private static readonly Guid _direct3D9 = new("783ACA0A-790E-4D7F-8451-AA850511C6B9");
    private static readonly TimeSpan _retryDelay = TimeSpan.FromMinutes(1);

    private readonly FrameCounter _counter = new();
    private TraceEventSession? _session;
    private DateTimeOffset _nextTry;

    public bool IsListening => _session is not null;

    public IReadOnlyList<FrameRate> Read()
    {
        if (!settings.Read().IsFrameRateEnabled)
        {
            Stop();
            return [];
        }

        if (_session is null && DateTimeOffset.UtcNow >= _nextTry)
        {
            Start();
        }

        return _counter.Drain();
    }

    public void Stop()
    {
        // Also ends the listening thread.
        _session?.Dispose();
        _session = null;
    }

    public void Dispose() => Stop();

    private void Start()
    {
        _nextTry = DateTimeOffset.UtcNow + _retryDelay;
        TraceEventSession? session = null;
        try
        {
            session = new TraceEventSession(SessionName);
            Listen(session, _dxgi, PresentEvent.DxgiIds);
            Listen(session, _direct3D9, PresentEvent.Direct3D9Ids);
            session.Source.AllEvents += OnEvent;
            _session = session;
            new Thread(() => session.Source.Process()) { IsBackground = true, Name = SessionName }.Start();
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or COMException)
        {
            // No administrator right in development, or too many sessions open in Windows.
            session?.Dispose();
            LogFailure(exception);
        }
    }

    private static void Listen(TraceEventSession session, Guid provider, IReadOnlyList<int> eventIds) =>
        session.EnableProvider(
            provider,
            TraceEventLevel.Informational,
            PresentKeyword,
            new TraceEventProviderOptions { EventIDsToEnable = [.. eventIds] });

    private void OnEvent(TraceEvent data)
    {
        var isPresent = data.ProviderGuid == _dxgi
            ? PresentEvent.IsDxgiImage((int)data.ID, data.EventData(), data.PointerSize)
            : data.ProviderGuid == _direct3D9 && PresentEvent.Direct3D9Ids.Contains((int)data.ID);
        if (isPresent)
        {
            _counter.Add(data.ProcessID, data.TimeStampRelativeMSec);
        }
    }

    [LoggerMessage(LogLevel.Warning, "The images of the games are not counted.")]
    private partial void LogFailure(Exception exception);
}
