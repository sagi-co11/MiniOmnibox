using System.Threading.Channels;
using MiniBox.CoreModels;
using MiniBox.Modules;
using MiniBox.Port;

namespace MiniBox.Chain;

public class GraphBuilder : IGraphBuilder
{
    private readonly List<IModule>  _modules;
    private Guid _graphId;

    public GraphBuilder()
    {
        _modules = new List<IModule>();
    }

    public IGraphBuilder AddModule(IModule module)
    {
        _modules.Add(module);
        return this;
    }


    public IGraphBuilder AddConnection(OutputPort outputPort, InputPort inputPort)
    {
        var channel = Channel.CreateUnbounded<SegmentRef>();

        inputPort.SegmentRefReader = channel.Reader;
        outputPort.SegmentRefWriter = channel.Writer;

        return this;
    }
    
    public Graph Build()
    {
        return new Graph()
        {
            GraphId = _graphId,
            Modules = _modules
        };
    }

    public IGraphBuilder AssignId(Guid id)
    {
        _graphId = id;
        return this;
    }

   
    
}