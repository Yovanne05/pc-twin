using System.Buffers.Binary;
using System.Text.Json;
using PcTwin.Core.Hardware;

namespace PcTwin.Infrastructure.Transport;

/// <summary>Wire format of the pipe: 4-byte little-endian length, then the UTF-8 JSON snapshot.</summary>
public static class SnapshotFraming
{
    public const int MaxFrameBytes = 1024 * 1024;

    private const int HeaderBytes = sizeof(int);

    public static async Task WriteAsync(Stream stream, HardwareSnapshot snapshot, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var payload = JsonSerializer.SerializeToUtf8Bytes(snapshot, WireJson.Options);
        if (payload.Length > MaxFrameBytes)
        {
            throw new InvalidDataException($"Snapshot of {payload.Length} bytes is over the limit.");
        }

        var frame = new byte[HeaderBytes + payload.Length];
        BinaryPrimitives.WriteInt32LittleEndian(frame, payload.Length);
        payload.CopyTo(frame, HeaderBytes);
        await stream.WriteAsync(frame, ct).ConfigureAwait(false);
    }

    /// <exception cref="EndOfStreamException">The other side closed the stream.</exception>
    /// <exception cref="InvalidDataException">The frame is malformed or out of bounds.</exception>
    public static async Task<HardwareSnapshot> ReadAsync(Stream stream, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var header = new byte[HeaderBytes];
        await stream.ReadExactlyAsync(header, ct).ConfigureAwait(false);

        // Checked before allocating: the length comes from the other process.
        var length = BinaryPrimitives.ReadInt32LittleEndian(header);
        if (length is <= 0 or > MaxFrameBytes)
        {
            throw new InvalidDataException($"Invalid frame length {length}.");
        }

        var payload = new byte[length];
        await stream.ReadExactlyAsync(payload, ct).ConfigureAwait(false);
        return Parse(payload);
    }

    private static HardwareSnapshot Parse(byte[] payload)
    {
        try
        {
            var snapshot = JsonSerializer.Deserialize<HardwareSnapshot>(payload, WireJson.Options)
                ?? throw new InvalidDataException("Snapshot is null.");
            SnapshotValidator.ThrowIfInvalid(snapshot);
            return snapshot;
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Snapshot is not valid JSON.", exception);
        }
    }
}
