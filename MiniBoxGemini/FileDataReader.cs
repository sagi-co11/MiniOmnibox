using Microsoft.Win32.SafeHandles;

namespace MiniBoxGemini;

public sealed class FileDataReader : IDataReader, IDisposable
{
    private readonly SafeFileHandle _fileHandle;

    public FileDataReader(string filePath)
    {
        _fileHandle = File.OpenHandle(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.Asynchronous);
    }

    public async ValueTask<ReadOnlyMemory<byte>> ReadAsync(SegmentReference segment, CancellationToken cancellationToken)
    {
        var buffer = new byte[segment.Length];
        await RandomAccess.ReadAsync(_fileHandle, buffer, segment.Offset, cancellationToken);
        return buffer;
    }

    public void Dispose()
    {
        _fileHandle.Dispose();
    }
}