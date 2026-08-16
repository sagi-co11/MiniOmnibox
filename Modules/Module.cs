using MiniBox.CoreModels;
using MiniBox.Port;

namespace MiniBox.Modules;

public class Module : IModule
{
    public void SetUp(ModuleContext moduleContext)
    {
        Console.WriteLine("Starting module");
    }

    public void TearDown(ModuleContext moduleContext)
    {
        Console.WriteLine("Finishing module");
    }
    
    public InputPort InputPort { get; set; }
    public OutputPort OutputPort { get; set; }

    public async Task ExecuteAsync(ModuleContext moduleContext)
    {
        await foreach (var segmentRef in InputPort.SegmentRefReader.ReadAllAsync())
        {
            var segment = InputPort.SegmentReader.ReadAsync(segmentRef);
            
        }
    }
}