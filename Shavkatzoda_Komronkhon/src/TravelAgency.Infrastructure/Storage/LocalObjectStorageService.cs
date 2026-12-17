using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using TravelAgency.Application.Interfaces;

namespace TravelAgency.Infrastructure.Storage;

/// <summary>Файловое объектное хранилище («бакет» в локальной папке), совместимое по ключам с S3/MinIO.</summary>
public sealed class LocalObjectStorageService : IFileStorageService
{
    private readonly string _bucketRootPath;

    public LocalObjectStorageService(IConfiguration configuration, IHostEnvironment environment)
    {
        var configuredPath = configuration["StorageSettings:BucketPath"] ?? "App_Data/DocubinetBucket";
        _bucketRootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, configuredPath))
            .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(_bucketRootPath);
    }

    public async Task UploadAsync(Stream fileStream, string storageKey, string contentType, CancellationToken ct = default)
    {
        var fullPath = GetSafePhysicalPath(storageKey);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var outputStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 65536,
            useAsync: true);

        await fileStream.CopyToAsync(outputStream, ct);
    }

    public Task<Stream?> DownloadAsync(string storageKey, CancellationToken ct = default)
    {
        var fullPath = GetSafePhysicalPath(storageKey);
        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 65536, useAsync: true);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storageKey, CancellationToken ct = default)
    {
        var fullPath = GetSafePhysicalPath(storageKey);
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    private string GetSafePhysicalPath(string storageKey)
    {
        var relativePath = storageKey.Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(_bucketRootPath, relativePath));

        // Защита от выхода за пределы бакета (path traversal): сравниваем с корнем, оканчивающимся разделителем.
        if (!fullPath.StartsWith(_bucketRootPath, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Недопустимый ключ объекта хранилища.");

        return fullPath;
    }
}
