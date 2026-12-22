namespace TravelAgency.Application.Interfaces;

public interface IFileStorageService
{
    Task UploadAsync(Stream fileStream, string storageKey, string contentType, CancellationToken ct = default);

    /// <summary>Открывает поток на чтение объекта или возвращает <c>null</c>, если объекта нет.</summary>
    Task<Stream?> DownloadAsync(string storageKey, CancellationToken ct = default);

    Task DeleteAsync(string storageKey, CancellationToken ct = default);
}
