namespace MiniBoxGemini;

public class ProcessingModule : Module
{
    public InputPort In1 { get; } = new();
    public InputPort In2 { get; } = new();
    public OutputPort Out { get; } = new();
    public override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var task1 = ProcessInputAsync(In1, cancellationToken);
        var task2 = ProcessInputAsync(In2, cancellationToken);
        
        await Task.WhenAll(task1, task2);
        
        Out.Complete();
    }

    private async Task ProcessInputAsync(InputPort port, CancellationToken ct)
    {
        await foreach (var segment in port.ReadAllAsync(ct))
        {
            var data = await DataReader.ReadAsync(segment, ct);
            await Out.WriteAsync(new SegmentReference(segment.Offset, segment.Length / 2), ct);
        }
    }
}