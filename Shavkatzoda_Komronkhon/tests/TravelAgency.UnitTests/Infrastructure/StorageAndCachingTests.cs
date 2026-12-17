using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using TravelAgency.Domain.Entities;
using TravelAgency.Infrastructure.Caching;
using TravelAgency.Infrastructure.Storage;

namespace TravelAgency.UnitTests.Infrastructure;

public sealed class LocalObjectStorageServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ta-storage-tests-" + Guid.NewGuid().ToString("N"));
    private readonly LocalObjectStorageService _storage;

    public LocalObjectStorageServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["StorageSettings:BucketPath"] = _root })
            .Build();
        var environment = Substitute.For<IHostEnvironment>();
        environment.ContentRootPath.Returns(Path.GetTempPath());
        environment.ContentRootFileProvider.Returns(new NullFileProvider());

        _storage = new LocalObjectStorageService(configuration, environment);
    }

    [Fact]
    public async Task Upload_ThenDownload_ReturnsSameContent()
    {
        await _storage.UploadAsync(new MemoryStream(Encoding.UTF8.GetBytes("hello")), "docs/2026/a.txt", "text/plain");

        await using var stream = await _storage.DownloadAsync("docs/2026/a.txt");
        using var reader = new StreamReader(stream!);
        (await reader.ReadToEndAsync()).Should().Be("hello");
    }

    [Fact]
    public async Task Download_MissingObject_ReturnsNull() =>
        (await _storage.DownloadAsync("missing/file.pdf")).Should().BeNull();

    [Theory]
    [InlineData("../outside.txt")]
    [InlineData("docs/../../outside.txt")]
    public async Task Upload_WithPathTraversal_Throws(string key)
    {
        var act = () => _storage.UploadAsync(new MemoryStream([1]), key, "text/plain");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Upload_ToSiblingFolderWithSamePrefix_Throws()
    {
        var sibling = $"../{Path.GetFileName(_root)}-evil/file.txt";

        var act = () => _storage.UploadAsync(new MemoryStream([1]), sibling, "text/plain");

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Delete_RemovesObject()
    {
        await _storage.UploadAsync(new MemoryStream([1]), "x/y.bin", "application/octet-stream");

        await _storage.DeleteAsync("x/y.bin");

        (await _storage.DownloadAsync("x/y.bin")).Should().BeNull();
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }
}

public class PrivateSetterJsonResolverTests
{
    [Fact]
    public void Tour_RoundTripsThroughJson_WithAllState()
    {
        var tour = TestData.Tour(price: 1500m, seats: 7);
        tour.AddRating(5);
        tour.Deactivate();

        var json = JsonSerializer.Serialize(tour, PrivateSetterJsonResolver.Options);
        var restored = JsonSerializer.Deserialize<Tour>(json, PrivateSetterJsonResolver.Options)!;

        restored.Should().BeEquivalentTo(tour, options => options.Excluding(t => t.RowVersion));
        restored.Id.Should().Be(tour.Id);
        restored.IsActive.Should().BeFalse();
        restored.AverageRating.Should().Be(5);
    }
}
