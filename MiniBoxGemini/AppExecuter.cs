namespace MiniBoxGemini;

public class AppExecuter : IAppExecuter
{
    public async Task ExecuteAsync(Graph[] graphs)
    {
        await Parallel.ForEachAsync(graphs, async (graph, ct) =>
        {
            await graph.RunAsync(ct);
        });
    }
}