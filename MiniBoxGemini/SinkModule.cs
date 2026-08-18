namespace MiniBoxGemini;

public class SinkModule : Module
{
    public InputPort In { get; } = new();
    public override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await foreach (var segment in In.ReadAllAsync(cancellationToken))
        {
            Console.WriteLine("Sink");
            var data = await DataReader.ReadAsync(segment, cancellationToken);
        }
    }
}