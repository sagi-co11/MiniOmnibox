using System.Threading.Channels;
using MiniBox.CoreModels;

namespace MiniBox.Port;

public class InputPort
{
    public ChannelReader<SegmentRef> SegmentRefReader { get; set; }
    public FileReader SegmentReader { get; set; }
}