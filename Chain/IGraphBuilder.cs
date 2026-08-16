using MiniBox.Modules;
using MiniBox.Port;

namespace MiniBox.Chain;

public interface IGraphBuilder
{
    IGraphBuilder AddModule(IModule module);
    IGraphBuilder AddConnection (OutputPort outputPort, InputPort inputPort);
    IGraphBuilder AssignId(Guid id);
    Graph Build();
}