namespace MiniBoxGemini;

public interface IDataReader
{
    ValueTask<ReadOnlyMemory<byte>> ReadAsync(SegmentReference segment, CancellationToken cancellationToken);
}