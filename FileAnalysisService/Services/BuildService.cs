using Contracts.Analysis;
using Contracts.Store;
using FileAnalysisService.Entities;
using FileAnalysisService.Interfaces;

namespace FileAnalysisService.Services;

public class BuildService
{
    private readonly IBuildChecker _checker;
    private readonly IReportRepository _repository;
    private readonly HttpClient _httpClient;

    public BuildService(IBuildChecker checker, IReportRepository repository, HttpClient httpClient)
    {
        _checker = checker;
        _repository = repository;
        _httpClient = httpClient;
    }

    public async Task<BuildReportResponse> AnalyzeAsync(AnalyzeSubmissionRequest request)
    {
        // Получаем ZIP-файл из FileStoringService
        var fileUrl = StoreApi.FileById.Replace("{fileId:guid}", request.FileId.ToString());
        var fileBytes = await _httpClient.GetByteArrayAsync(fileUrl);

        // Временно помещаем ZIP в память
        await using var stream = new MemoryStream(fileBytes);

        // Проверяем архив
        var result = _checker.Check(stream);

        // Собираем отчёт
        var report = new ReportEntity
        {
            ReportId = Guid.NewGuid(),
            SubmissionId = request.SubmissionId,
            StudentName = request.StudentName,
            AssignmentId = request.AssignmentId,
            Success = result.Success,
            Details = result.Details,
            CreatedAt = DateTime.UtcNow
        };
        // Сохраняем отчёт
        await _repository.AddAsync(report);
        return ToResponse(report);
    }

    // Отчёты по заданию
    public async Task<List<BuildReportResponse>> GetByAssignmentAsync(string assignmentId, string mode = "all")
    {
        var reports = await _repository.GetByAssignmentAsync(assignmentId);

        IEnumerable<ReportEntity> selected = mode.ToLowerInvariant() switch
        {
            "latest" => reports
                .GroupBy(r => r.StudentName)
                .Select(g => g.OrderByDescending(r => r.CreatedAt).First()),

            "best" => reports
                .GroupBy(r => r.StudentName)
                .Select(g => g.OrderByDescending(r => r.Success)
                    .ThenByDescending(r => r.CreatedAt)
                    .First()),

            _ => reports
        };

        return selected.Select(ToResponse).ToList();
    }
    
    // Отчёт по конкретной сдаче; null, если отчёта нет
    public async Task<BuildReportResponse?> GetBySubmissionAsync(Guid submissionId)
    {
        var report = await _repository.GetBySubmissionIdAsync(submissionId);
        return report is null ? null : ToResponse(report);
    }

    // Преобразуем внутреннюю сущность в ответ для Gateway
    private static BuildReportResponse ToResponse(ReportEntity r) => new(
        r.ReportId,
        r.SubmissionId,
        r.AssignmentId,
        r.StudentName,
        r.Success,
        r.Details,
        r.CreatedAt);
}