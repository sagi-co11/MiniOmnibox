namespace MiniBoxDataFlow.Models;

public record SegmentRef(string FilePath, long Offset, ushort Count);