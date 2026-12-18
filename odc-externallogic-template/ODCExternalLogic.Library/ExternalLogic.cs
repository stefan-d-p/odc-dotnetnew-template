using System.Text;
using OutSystems.ExternalLibraries.SDK;
using OutSystems.ExternalLibraries.SDK.FileStorage;

namespace ODCExternalLogicNs;

public class ExternalLogic : IExternalLogic
{
    // Resolved on first use, so actions that don't touch files work without a file storage.
    // In ODC the SDK provides the storage; unit tests register InMemoryFileStorage instead.
    private IFileStorage? _fileStorage;
    private IFileStorage FileStorageInstance => _fileStorage ??= FileStorage.GetInstance();

    public string Echo(string message)
    {
        return message;
    }

    public IOSFile ToUpperCase(IOSFile textFile)
    {
        // Server actions are synchronous: block once on the async File Storage work.
        return ToUpperCaseAsync(textFile).GetAwaiter().GetResult();
    }

    private async Task<IOSFile> ToUpperCaseAsync(IOSFile textFile, CancellationToken cancellationToken = default)
    {
        // IOSFile has no file name; it is part of the file metadata.
        var metadata = await FileStorageInstance.GetFileMetadataAsync(textFile, cancellationToken);
        var fileName = metadata.GetMetadata(IFileMetadata.Keys.FileName) ?? "file.txt";

        // Streaming keeps the memory footprint bounded regardless of the file size.
        return await FileStorageInstance.CreateFileFromWriterAsync(
            $"upper_{fileName}",
            "text/plain",
            async (destination, token) =>
            {
                await using var source = await FileStorageInstance.ReadFileAsStreamAsync(textFile, token);
                using var reader = new StreamReader(source, Encoding.UTF8);
                // The SDK owns the destination stream, so leave it open.
                await using var writer = new StreamWriter(destination, new UTF8Encoding(false), leaveOpen: true);
                var buffer = new char[8192];
                int read;
                while ((read = await reader.ReadAsync(buffer, token)) > 0)
                {
                    for (var i = 0; i < read; i++)
                    {
                        buffer[i] = char.ToUpperInvariant(buffer[i]);
                    }
                    await writer.WriteAsync(buffer.AsMemory(0, read), token);
                }
            },
            cancellationToken: cancellationToken);
    }
}
