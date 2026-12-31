using System.Buffers.Binary;
using System.Text;
using PcTwin.Core.Hardware;
using PcTwin.Infrastructure.Transport;

namespace PcTwin.Unit.Tests.Transport;

public class SnapshotFramingTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task ReadAsync_WrittenSnapshots_AreReadInOrder()
    {
        using var stream = new MemoryStream();
        await SnapshotFraming.WriteAsync(stream, Snapshots.Of(Snapshots.Component(ComponentKind.Cpu, 50)), Ct);
        await SnapshotFraming.WriteAsync(stream, Snapshots.Of(Snapshots.Component(ComponentKind.Gpu, 60)), Ct);
        stream.Position = 0;

        var first = await SnapshotFraming.ReadAsync(stream, Ct);
        var second = await SnapshotFraming.ReadAsync(stream, Ct);

        Assert.Equal(50, first.Components[0].Sensors[0].Value);
        Assert.Equal(ComponentKind.Gpu, second.Components[0].Kind);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MaxValue)]
    public async Task ReadAsync_LengthOutOfBounds_IsRefused(int length)
    {
        var header = new byte[sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(header, length);

        await Assert.ThrowsAsync<InvalidDataException>(() => SnapshotFraming.ReadAsync(new MemoryStream(header), Ct));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("""{"protocolVersion":1,"capturedAt":"2026-12-30T18:00:00Z","components":[],"frames":[]}""")]
    [InlineData("""{"protocolVersion":2,"capturedAt":"2026-12-30T18:00:00Z"}""")]
    [InlineData("""{"protocolVersion":2,"capturedAt":"2026-12-30T18:00:00Z","components":[null],"frames":[]}""")]
    [InlineData("""{"protocolVersion":2,"capturedAt":"2026-12-30T18:00:00Z","components":[],"frames":[],"extra":1}""")]
    [InlineData("""{"protocolVersion":2,"capturedAt":"2026-12-30T18:00:00Z","components":[{"id":"","name":"x","kind":"CPU","sensors":[]}],"frames":[]}""")]
    [InlineData("""{"protocolVersion":2,"capturedAt":"2026-12-30T18:00:00Z","components":[{"id":"x","name":"x","kind":"TOASTER","sensors":[]}],"frames":[]}""")]
    [InlineData("""{"protocolVersion":2,"capturedAt":"2026-12-30T18:00:00Z","components":[],"frames":[{"processId":1,"framesPerSecond":0,"slowestMilliseconds":1}]}""")]
    public async Task ReadAsync_InvalidPayload_IsRefused(string json) =>
        await Assert.ThrowsAsync<InvalidDataException>(() => SnapshotFraming.ReadAsync(Frame(json), Ct));

    [Fact]
    public async Task ReadAsync_ClosedStream_SignalsTheEnd() =>
        await Assert.ThrowsAsync<EndOfStreamException>(() => SnapshotFraming.ReadAsync(new MemoryStream(), Ct));

    private static MemoryStream Frame(string json)
    {
        var payload = Encoding.UTF8.GetBytes(json);
        var frame = new byte[sizeof(int) + payload.Length];
        BinaryPrimitives.WriteInt32LittleEndian(frame, payload.Length);
        payload.CopyTo(frame, sizeof(int));
        return new MemoryStream(frame);
    }
}
