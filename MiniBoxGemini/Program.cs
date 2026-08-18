using MiniBoxGemini;

var dataSource = new FileDataReader("Samples\\Sample");

var source = new SourceModule();

var processingModule = new ProcessingModule();

var sink = new SinkModule();

var graph = new GraphBuilder()
    .SetDataSource(dataSource)
    .AddModule(source)
    .AddModule(processingModule)
    .AddModule(sink)
    .Connect(source.Out1, processingModule.In1)
    .Connect(source.Out2, processingModule.In2)
    .Connect(processingModule.Out, sink.In)
    .Build();
    
IAppExecuter appExecuter = new AppExecuter();
await appExecuter.ExecuteAsync([graph]);