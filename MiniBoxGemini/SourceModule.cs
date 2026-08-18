namespace MiniBoxGemini;

public class SourceModule : Module
{
    public OutputPort Out1 { get; } = new();
    public OutputPort Out2 { get; } = new();

    public override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await Out1.WriteAsync(new SegmentReference(0, 1024), cancellationToken);
        await Out2.WriteAsync(new SegmentReference(1024, 2048), cancellationToken);

        Out1.Complete();
        Out2.Complete();
    }
}