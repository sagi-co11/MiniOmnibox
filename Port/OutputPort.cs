using System.Threading.Channels;
using MiniBox.CoreModels;

namespace MiniBox.Port;

public class OutputPort
{
    public ChannelWriter<SegmentRef> SegmentRefWriter { get; set; }
    public FileWriter SegmentWriter { get; set; }
}