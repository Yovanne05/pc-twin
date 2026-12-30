using PcTwin.Contracts.Hardware;

namespace PcTwin.Service.Sensors;

/// <summary>
/// Lets the live view and the recorder use the same sensors, one at a time.
/// The driver is only opened at the first read: with every feature off, the service touches nothing.
/// </summary>
internal sealed class SharedSensorReader(Func<ISensorReader> open, TimeProvider timeProvider) : ISensorReader, IDisposable
{
    // Just under the interval of the live view, so that each of its reads is a new one.
    private static readonly TimeSpan _maxAge = TimeSpan.FromMilliseconds(800);

    private readonly Lock _lock = new();
    private ISensorReader? _reader;
    private HardwareSnapshot? _last;
    private long _lastReadAt;

    public HardwareSnapshot Read()
    {
        lock (_lock)
        {
            if (_last is null || timeProvider.GetElapsedTime(_lastReadAt) >= _maxAge)
            {
                _reader ??= open();
                _last = _reader.Read();
                _lastReadAt = timeProvider.GetTimestamp();
            }

            return _last;
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            (_reader as IDisposable)?.Dispose();
            _reader = null;
        }
    }
}
