using MiniBox.CoreModels;

namespace MiniBox.Port;

public class FileReader
{
    public Task<Segment> ReadAsync(SegmentRef segmentRef)
    {
        return Task.CompletedTask;
    }
}

public class FileWriter
{
    public Task WriteAsync(Segment segment)
    {
        return Task.CompletedTask;
    }
}