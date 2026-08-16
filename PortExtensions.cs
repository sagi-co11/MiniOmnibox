using MiniBox.CoreModels;
using MiniBox.Port;

namespace MiniBox;

public static class PortExtensions
{
    public static async Task<Segment> ReadSegmentAsync(this InputPort inputPort)
    {
        var segmentRef = await inputPort.SegmentRefReader.ReadAsync();
        var segment = await inputPort.SegmentReader.ReadAsync(segmentRef);
        return segment;
    }

    public static async Task<Segment[]> ReadSegmentFromMultiplePortsAsync(params InputPort[] ports)
    {
        var results = await Task.WhenAll(ports.Select(port =>
            port.ReadSegmentAsync()));

        return results;
    }
    
    public static async Task WriteSegmentAsync(this OutputPort outputPort,
        Segment segment)
    {

        await outputPort.SegmentRefWriter.WriteAsync(segment.SegmentRef);
        await outputPort.SegmentWriter.WriteAsync(segment);
        return segment;
    }
}