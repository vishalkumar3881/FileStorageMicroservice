using FileService.Application.Interfaces;

namespace FileService.Infrastructure.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;

    public LocalFileStorage()
    {
        _basePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        var filePath = Path.Combine(_basePath, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(stream);

        return fileName;
    }

    public async Task<Stream> DownloadAsync(string fileName)
    {
        var filePath = Path.Combine(_basePath, fileName);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("File not found.");

        return await Task.FromResult(File.OpenRead(filePath));
    }

    public async Task DeleteAsync(string fileName)
    {
        var filePath = Path.Combine(_basePath, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        await Task.CompletedTask;
    }
}
