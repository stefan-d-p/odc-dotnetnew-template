using System.Text;
using ODCExternalLogicNs.Test.FileStorageTesting;
using OutSystems.ExternalLibraries.SDK;
using OutSystems.ExternalLibraries.SDK.FileStorage;

namespace ODCExternalLogicNs.Test;

/// <summary>
/// Shows how to test actions that use the File Storage SDK without an ODC environment:
/// register <see cref="InMemoryFileStorage"/> with FileStorage.Configure before each test.
/// </summary>
// FileStorage is process-wide static state, so these tests must not run in parallel.
[NonParallelizable]
public class FileStorageTests
{
    private InMemoryFileStorage _storage = null!;
    private IExternalLogic _actions = null!;

    [SetUp]
    public void SetUp()
    {
        // Reset first: Configure does not replace an instance that is already cached.
        FileStorage.Reset();
        _storage = new InMemoryFileStorage();
        FileStorage.Configure(() => _storage);
        _actions = new ExternalLogic();
    }

    [TearDown]
    public void TearDown() => FileStorage.Reset();

    [Test]
    public async Task ToUpperCase_Returns_UpperCaseFile()
    {
        // Seed an input file, as an ODC app would pass it to the action.
        var input = await _storage.CreateFileAsync(
            "hello.txt", "text/plain", Encoding.UTF8.GetBytes("Hello ODC"));

        var result = _actions.ToUpperCase(input);

        // Read the created file back from the in-memory storage.
        var content = Encoding.UTF8.GetString(await _storage.ReadFileAsync(result));
        var metadata = await _storage.GetFileMetadataAsync(result);
        Assert.Multiple(() =>
        {
            Assert.That(content, Is.EqualTo("HELLO ODC"));
            Assert.That(result.ContentType, Is.EqualTo("text/plain"));
            Assert.That(metadata.GetMetadata(IFileMetadata.Keys.FileName), Is.EqualTo("upper_hello.txt"));
        });
    }
}
