using System.Text.Json;
using FileStoringService.Entities;
using FileStoringService.Interfaces;

namespace FileStoringService.Storage;

// хранилище учета сдач
public class JsonSubmissionRepository : ISubmissionRepository
{
    private readonly string _filePath;
    private static readonly SemaphoreSlim FileLock = new(1, 1);

    public JsonSubmissionRepository(IWebHostEnvironment environment, IConfiguration config)
    {
        var root = config["Storage:Root"] ?? Path.Combine(environment.ContentRootPath, "Data");
        _filePath = Path.Combine(root, "submissions.json");
    }

    public async Task AddAsync(SubmissionEntity submission)
    {
        await FileLock.WaitAsync();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            var submissions = await ReadAllAsync();
            submissions.Add(submission);

            var updatedJson = JsonSerializer.Serialize(submissions, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, updatedJson);
        }
        finally
        {
            FileLock.Release();
        }
    }

    public async Task<SubmissionEntity?> GetByFileIdAsync(Guid fileId)
    {
        await FileLock.WaitAsync();
        try
        {
            var submissions = await ReadAllAsync();
            return submissions.FirstOrDefault(s => s.FileId == fileId);
        }
        finally
        {
            FileLock.Release();
        }
    }

    // Читаем весь список из файла: если файла нет, возвращаем пустой список
    private async Task<List<SubmissionEntity>> ReadAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<SubmissionEntity>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<SubmissionEntity>>(json) ?? new List<SubmissionEntity>();
    }
}