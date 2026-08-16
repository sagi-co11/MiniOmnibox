using MiniBox.Chain;
using MiniBox.Modules;

var moduleA = new Module();
var moduleB = new Module();

Graph graph = new GraphBuilder()
    .AssignId(Guid.NewGuid())
    .AddModule(moduleA)
    .AddModule(moduleB)
    .AddConnection(moduleA.OutputPort, moduleB.InputPort)
    .Build();
    
IExecuter executer = new GraphExecuter();
await executer.ExecuteAsync([graph]);