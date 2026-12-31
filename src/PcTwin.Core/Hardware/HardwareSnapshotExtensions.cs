namespace PcTwin.Core.Hardware;

public static class HardwareSnapshotExtensions
{
    public static HardwareComponent? Find(this HardwareSnapshot snapshot, ComponentKind kind, string? name = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Components.FirstOrDefault(
            component => component.Kind == kind && (name is null || component.Name == name));
    }
}
