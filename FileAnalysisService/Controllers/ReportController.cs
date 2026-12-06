using Contracts.Analysis;
using FileAnalysisService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysisService.Controllers;

[ApiController]
public class ReportsController : ControllerBase
{
    private readonly BuildService _service;

    public ReportsController(BuildService service)
    {
        _service = service;
    }

    // POST /reports
    [HttpPost(AnalysisApi.Reports)]
    public async Task<IActionResult> Create([FromBody] AnalyzeSubmissionRequest request)
    {
        if (request.SubmissionId == Guid.Empty)
            ModelState.AddModelError(nameof(request.SubmissionId), "Некорректный SubmissionId");

        if (request.FileId == Guid.Empty)
            ModelState.AddModelError(nameof(request.FileId), "Некорректный FileId");

        if (string.IsNullOrWhiteSpace(request.StudentName))
            ModelState.AddModelError(nameof(request.StudentName), "Укажите имя студента");

        if (string.IsNullOrWhiteSpace(request.AssignmentId))
            ModelState.AddModelError(nameof(request.AssignmentId), "Укажите задание");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);
        try
        {
            var response = await _service.AnalyzeAsync(request);
            return Ok(response);
        }
        catch (TaskCanceledException)
        {
            return Problem(title: "Store не ответил вовремя", statusCode: 504);
        }
        catch (HttpRequestException ex)
        {
            return Problem(title: "FileStoringService недоступен или файл не найден", detail: ex.Message, statusCode: 502);
        }
    }
    
    // GET /submissions/{submissionId}/report: отчёт по одной сдаче
    [HttpGet(AnalysisApi.ReportBySubmission)]
    public async Task<IActionResult> GetBySubmission(Guid submissionId)
    {
        var report = await _service.GetBySubmissionAsync(submissionId);
        return report is null ? NotFound() : Ok(report);
    }
    
    
    // GET /assignments/{assignmentId}/reports?mode=all|latest|best
    [HttpGet(AnalysisApi.ReportsByAssignment)]
    public async Task<IActionResult> GetByAssignment(string assignmentId, [FromQuery] string mode = "all")
    {
        var reports = await _service.GetByAssignmentAsync(assignmentId, mode);
        return Ok(reports);
    }
}