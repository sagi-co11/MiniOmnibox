using System.Threading.Channels;

namespace MiniBoxGemini;

public class GraphBuilder
{
    private readonly List<Module> _modules = new();
    private IDataReader? _dataReader;

    public GraphBuilder AddModule(Module module)
    {
        module.DataReader = _dataReader!;
        _modules.Add(module);
        return this;
    }

    public GraphBuilder Connect(OutputPort source, InputPort destination, int capacity = 100)
    {
        var channel = Channel.CreateBounded<SegmentReference>(new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = true
        });

        source.Writer = channel.Writer;
        destination.Reader = channel.Reader;

        return this;
    }

    public GraphBuilder SetDataSource(IDataReader dataReader)
    {
        _dataReader = dataReader;
        
        foreach (var module in _modules)
        {
            module.DataReader = dataReader;
        }
        
        return this;
    }

    public Graph Build()
    {
        return new Graph(_modules);
    }
}