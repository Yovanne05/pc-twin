using System.Buffers.Binary;

namespace PcTwin.Service.Games;

/// <summary>Recognizes the events written each time a program shows an image. Numbers from the PresentMon sources.</summary>
internal static class PresentEvent
{
    private const uint TestFlag = 1;

    /// <summary>Present_Start and PresentMultiplaneOverlay_Start.</summary>
    public static IReadOnlyList<int> DxgiIds { get; } = [42, 55];

    /// <summary>Present_Start.</summary>
    public static IReadOnlyList<int> Direct3D9Ids { get; } = [1];

    /// <param name="id">Number of the event.</param>
    /// <param name="data">Address of the swap chain, then the flags.</param>
    /// <param name="pointerSize">Size of the address: 4 bytes in a 32-bit game.</param>
    public static bool IsDxgiImage(int id, ReadOnlySpan<byte> data, int pointerSize)
    {
        if (!DxgiIds.Contains(id) || data.Length < pointerSize + sizeof(uint))
        {
            return false;
        }

        // A test only asks whether the window is visible: no image is shown.
        return (BinaryPrimitives.ReadUInt32LittleEndian(data[pointerSize..]) & TestFlag) == 0;
    }
}
