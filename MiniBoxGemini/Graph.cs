namespace MiniBoxGemini;

public class Graph
{
    private readonly IReadOnlyCollection<Module> _modules;

    public Graph(IReadOnlyCollection<Module> modules)
    {
        _modules = modules;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var tasks = new List<Task>(_modules.Count);
        
        foreach (var module in _modules)
        {
            tasks.Add(Task.Run(() => module.ExecuteAsync(cancellationToken), cancellationToken));
        }

        await Task.WhenAll(tasks);
    }
}