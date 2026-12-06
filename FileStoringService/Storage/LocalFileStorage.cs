using FileStoringService.Interfaces;

namespace FileStoringService.Storage;

//хранилище файлов: файл лежит под именем fileId (GUID), а не под исходным именем
public class LocalFileStorage : IFileStorage
{
    private readonly string _uploadPath;

    public LocalFileStorage(IWebHostEnvironment environment, IConfiguration config)
    {
        var root = config["Storage:Root"] ?? Path.Combine(environment.ContentRootPath, "Data");
        _uploadPath = Path.Combine(root, "files");
    }
    public async Task<string> SaveAsync(IFormFile file, Guid fileId)
    {
        Directory.CreateDirectory(_uploadPath);
        var filePath = Path.Combine(_uploadPath, fileId.ToString());
        await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        await file.CopyToAsync(stream);
        return filePath;
    }

    public Stream? OpenRead(Guid fileId)
    {
        var filePath = Path.Combine(_uploadPath, fileId.ToString());
        return File.Exists(filePath) ? File.OpenRead(filePath) : null;
    }
}
