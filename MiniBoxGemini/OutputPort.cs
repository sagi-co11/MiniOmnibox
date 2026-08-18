using System.Threading.Channels;

namespace MiniBoxGemini;

public class OutputPort
{
    public ChannelWriter<SegmentReference>? Writer { get; set; }

    public async ValueTask WriteAsync(SegmentReference segment, CancellationToken ct = default)
    {
        if (Writer != null)
        {
            await Writer.WriteAsync(segment, ct);
        }
    }

    public void Complete()
    {
        Writer?.Complete();
    }
}