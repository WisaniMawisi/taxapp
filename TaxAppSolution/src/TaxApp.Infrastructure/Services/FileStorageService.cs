using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TaxApp.Application.Interfaces;

namespace TaxApp.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _rootPath;
    private readonly ILogger<FileStorageService> _logger;

    public FileStorageService(IConfiguration config, ILogger<FileStorageService> logger)
    {
        _logger = logger;
        var configured = config["Storage:SlipsPath"] ?? "storage/slips";
        _rootPath = Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(AppContext.BaseDirectory, configured);
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream stream, string originalFileName, Guid userId, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(originalFileName);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".bin";

        var userDir = Path.Combine(_rootPath, userId.ToString());
        Directory.CreateDirectory(userDir);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(userDir, fileName);

        await using var fs = File.Create(fullPath);
        await stream.CopyToAsync(fs, ct);

        // Return relative path
        var relative = Path.Combine(userId.ToString(), fileName).Replace('\\', '/');
        _logger.LogInformation("Saved slip to {Path}", relative);
        return relative;
    }

    public Task<Stream> OpenReadAsync(string relativePath, CancellationToken ct = default)
    {
        var fullPath = GetAbsolutePath(relativePath);
        if (!File.Exists(fullPath)) throw new FileNotFoundException("Slip file missing", fullPath);
        Stream s = File.OpenRead(fullPath);
        return Task.FromResult(s);
    }

    public Task DeleteAsync(string relativePath)
    {
        var fullPath = GetAbsolutePath(relativePath);
        if (File.Exists(fullPath)) File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public string GetAbsolutePath(string relativePath) =>
        Path.Combine(_rootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
}