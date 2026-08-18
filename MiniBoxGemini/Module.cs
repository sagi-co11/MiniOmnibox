namespace MiniBoxGemini;

public abstract class Module
{
    public IDataReader DataReader { get; set; }
    public abstract Task ExecuteAsync(CancellationToken cancellationToken);
}