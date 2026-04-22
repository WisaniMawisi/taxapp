namespace TaxApp.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream stream, string originalFileName, Guid userId, CancellationToken ct = default);
    Task<Stream> OpenReadAsync(string relativePath, CancellationToken ct = default);
    Task DeleteAsync(string relativePath);
    string GetAbsolutePath(string relativePath);
}
