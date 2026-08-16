using MiniBox.Modules;

namespace MiniBox.Chain;

public interface IExecuter
{
    Task ExecuteAsync(IEnumerable<Graph> graphs);
}