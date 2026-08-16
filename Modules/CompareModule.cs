using MiniBox.CoreModels;
using MiniBox.Port;

namespace MiniBox.Modules;

public class CompareModule : IModule
{
    public InputPort InputPort { get; set; }
    public InputPort InputPort2 { get; set; }
    
    public OutputPort OutputPort { get; set; }
    
    public void SetUp(ModuleContext moduleContext)
    {
        Console.WriteLine("setting up");
    }

    public void TearDown(ModuleContext moduleContext)
    {
        Console.WriteLine("tear down");
    }

    public async Task ExecuteAsync(ModuleContext moduleContext)
    {
        while (true)
        {
            var results = await PortExtensions.
                ReadSegmentFromMultiplePortsAsync(InputPort, InputPort2);

            var segment1 = results[0];
            var segment2 = results[1];

            await OutputPort.WriteSegmentAsync(segment1);
        }
    }
}