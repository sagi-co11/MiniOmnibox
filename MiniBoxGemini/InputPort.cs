using System.Threading.Channels;

namespace MiniBoxGemini;

public class InputPort
{
    public ChannelReader<SegmentReference>? Reader { get; set; }

    public async IAsyncEnumerable<SegmentReference> ReadAllAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        if (Reader == null) yield break;

        await foreach (var item in Reader.ReadAllAsync(ct))
        {
            yield return item;
        }
    }
}