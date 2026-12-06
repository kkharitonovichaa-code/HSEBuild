using System.Text.Json;
using FileAnalysisService.Entities;
using FileAnalysisService.Interfaces;

namespace FileAnalysisService.Storage;

public class JsonReportRepository : IReportRepository
{
    private readonly string _filePath;
    private static readonly SemaphoreSlim FileLock = new(1, 1);

    public JsonReportRepository(IWebHostEnvironment environment, IConfiguration config)
    {
        var root = config["Storage:Root"] ?? Path.Combine(environment.ContentRootPath, "Data");
        _filePath = Path.Combine(root, "reports.json");
    }

    public async Task AddAsync(ReportEntity report)
    {
        await FileLock.WaitAsync();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            var reports = await ReadAllAsync();
            reports.Add(report);

            var json = JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
        }
        finally
        {
            FileLock.Release();
        }
    }

    public async Task<List<ReportEntity>> GetByAssignmentAsync(string assignmentId)
    {
        await FileLock.WaitAsync();
        try
        {
            var reports = await ReadAllAsync();
            return reports
                .Where(r => string.Equals(r.AssignmentId, assignmentId, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        finally
        {
            FileLock.Release();
        }
    }

    private async Task<List<ReportEntity>> ReadAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<ReportEntity>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<ReportEntity>>(json) ?? new List<ReportEntity>();
    }
    
    public async Task<ReportEntity?> GetBySubmissionIdAsync(Guid submissionId)
    {
        await FileLock.WaitAsync();
        try
        {
            var reports = await ReadAllAsync();
            return reports.FirstOrDefault(r => r.SubmissionId == submissionId);
        }
        finally
        {
            FileLock.Release();
        }
    }
}