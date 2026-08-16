using System.Threading.Tasks.Dataflow;
using MiniBoxDataFlow.Models;

var splitToSegmentsBlock = new TransformManyBlock<GraphInput, SegmentRef>(input =>
{
    byte[] bytes = new byte[input.SegmentSize];
    using var fileStream = File.OpenRead(input.FilePath);
    List<SegmentRef> segmentRefs = new List<SegmentRef>();

    bool continueReadFile = true;
    while (continueReadFile )
    {
        long offset = fileStream.Position;
        int bytesRead = fileStream.Read(bytes, 0, bytes.Length);

        if (bytesRead == 0)
        {
            break;
        }
        
        if (bytesRead != bytes.Length)
        {
            bytes = bytes.AsSpan().Slice(0, bytesRead).ToArray();
        }

        continueReadFile = bytesRead != 0;

        segmentRefs.Add(new SegmentRef(input.FilePath, offset, (ushort)bytesRead));
    }

    return segmentRefs;
});

var splitToSegmentsBlock2 = new TransformManyBlock<GraphInput, SegmentRef>(input =>
{
    byte[] bytes = new byte[input.SegmentSize];
    using var fileStream = File.OpenRead(input.FilePath);
    List<SegmentRef> segmentRefs = new List<SegmentRef>();

    bool continueReadFile = true;
    while (continueReadFile )
    {
        long offset = fileStream.Position;
        int bytesRead = fileStream.Read(bytes, 0, bytes.Length);

        if (bytesRead == 0)
        {
            break;
        }
        
        if (bytesRead != bytes.Length)
        {
            bytes = bytes.AsSpan().Slice(0, bytesRead).ToArray();
        }

        continueReadFile = bytesRead != 0;

        segmentRefs.Add(new SegmentRef(input.FilePath, offset, (ushort)bytesRead));
    }

    return segmentRefs;
});

var joinNetworkAndMemoryResources =
    new JoinBlock<SegmentRef, SegmentRef>(
        new GroupingDataflowBlockOptions
        {
            Greedy = false
        });

var networkMemoryAction =
    new ActionBlock<Tuple<SegmentRef, SegmentRef>>(
        data =>
        {
            // Print a message.
            Console.WriteLine("Network worker: using resources...");

            // Simulate a lengthy operation that uses the resources.
            Thread.Sleep(new Random().Next(500, 2000));

            // Print a message.
            Console.WriteLine("Network worker: finished using resources...");
        });
var linkOptions = new DataflowLinkOptions { PropagateCompletion = true };

splitToSegmentsBlock.LinkTo(joinNetworkAndMemoryResources.Target1, linkOptions);
splitToSegmentsBlock2.LinkTo(joinNetworkAndMemoryResources.Target2, linkOptions);
joinNetworkAndMemoryResources.LinkTo(networkMemoryAction, linkOptions);

splitToSegmentsBlock.Post(new GraphInput(
    "C:\\Code\\MiniBox\\MiniBoxDataFlow\\Samples\\Sample", 21));

splitToSegmentsBlock2.Post(new GraphInput(
    "C:\\Code\\MiniBox\\MiniBoxDataFlow\\Samples\\Sample", 21));

splitToSegmentsBlock.Complete();
splitToSegmentsBlock2.Complete();

networkMemoryAction.Completion.Wait();