using MiniBox.Modules;

namespace MiniBox.Chain;

public class Graph
{
    public Guid GraphId { get; set; }
    public List<IModule> Modules { get; set; }
}