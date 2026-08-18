namespace MiniBoxGemini;

public interface IAppExecuter
{
    Task ExecuteAsync(Graph[] graph);
}