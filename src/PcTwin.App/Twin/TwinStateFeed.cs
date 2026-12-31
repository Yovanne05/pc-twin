using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using PcTwin.Core.Diagnostics;
using PcTwin.Core.Hardware;
using PcTwin.Core.Twin;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.App.Twin;

/// <summary>Reads the sensor service and reconnects by itself when it goes away.</summary>
internal sealed class TwinStateFeed(string pipeName, DiagnosticEngine engine, Func<DiagnosticFacts> facts)
{
    private static readonly TimeSpan _connectTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan _retryDelay = TimeSpan.FromSeconds(1);

    public async IAsyncEnumerable<TwinState> ReadAllAsync([EnumeratorCancellation] CancellationToken ct)
    {
        while (true)
        {
            await using var pipe = await TryConnectAsync(ct);
            while (pipe is not null && await TryReadAsync(pipe, ct) is { } snapshot)
            {
                yield return TwinState.From(snapshot, facts(), engine);
            }

            yield return TwinState.Disconnected;
            await Task.Delay(_retryDelay, ct);
        }
    }

    private async Task<NamedPipeClientStream?> TryConnectAsync(CancellationToken ct)
    {
        // Anonymous: the other end cannot act on behalf of the user.
        var pipe = new NamedPipeClientStream(
            ".", pipeName, PipeDirection.In, PipeOptions.Asynchronous, TokenImpersonationLevel.Anonymous);
        try
        {
            await pipe.ConnectAsync(_connectTimeout, ct);
            return pipe;
        }
        catch (Exception exception)
        {
            await pipe.DisposeAsync();
            if (exception is TimeoutException or IOException or UnauthorizedAccessException)
            {
                return null;
            }

            throw;
        }
    }

    private static async Task<HardwareSnapshot?> TryReadAsync(NamedPipeClientStream pipe, CancellationToken ct)
    {
        try
        {
            return await SnapshotFraming.ReadAsync(pipe, ct);
        }
        catch (Exception exception) when (exception is IOException or InvalidDataException)
        {
            // Service stopped, or sent something invalid: start again from a clean connection.
            return null;
        }
    }
}
