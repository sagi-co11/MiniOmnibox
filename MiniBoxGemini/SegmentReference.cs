namespace MiniBoxGemini;

public readonly struct SegmentReference
{
    public long Offset { get; }
    public long Length { get; }

    public SegmentReference(long offset, long length)
    {
        Offset = offset;
        Length = length;
    }
}