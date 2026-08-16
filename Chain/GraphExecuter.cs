using MiniBox.CoreModels;

namespace MiniBox.Chain;

public class GraphExecuter : IExecuter
{
    public Task ExecuteAsync(IEnumerable<Graph> graphs)
    {
        foreach (var graph in graphs)
        {
            ModuleContext ctx = new ModuleContext {RunId = Guid.NewGuid()};
            
            foreach (var module in graph.Modules)
            {
                module.SetUp(ctx);
                module.ExecuteAsync(ctx);
            }

            
        
            foreach (var module in _modules)
            {
                module.TearDown(ctx);
            }
        }
    }
}