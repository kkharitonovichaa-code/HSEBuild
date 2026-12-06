using System.Net;
using ApiGateway.Rendering;
using ApiGateway.DTO;
using Contracts.Analysis;
using Contracts.Store;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
public class GatewayController : ControllerBase
{
    private readonly IHttpClientFactory _factory;
    public GatewayController(IHttpClientFactory factory) => _factory = factory;

    // POST /submissions: сохранить файл => проанализировать => вернуть результат
    [HttpPost("/submissions")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Submit([FromForm] SubmissionForm form, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(form.StudentName))
            ModelState.AddModelError(nameof(form.StudentName), "Укажите имя студента");
        if (string.IsNullOrWhiteSpace(form.AssignmentId))
            ModelState.AddModelError(nameof(form.AssignmentId), "Укажите задание");
        if (form.File is null)
            ModelState.AddModelError(nameof(form.File), "Приложите файл");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // Store: сохранить файл
        StoredResponse stored;
        try
        {
            // получение формы: текстовые поля + файл
            using var content = new MultipartFormDataContent(); // форма для http запроса
            content.Add(new StringContent(form.StudentName!), StoreApi.StudentNameField);
            content.Add(new StringContent(form.AssignmentId!), StoreApi.AssignmentIdField);
            await using var fs = form.File!.OpenReadStream();
            content.Add(new StreamContent(fs), StoreApi.FileField, form.File.FileName);

            var resp = await _factory.CreateClient("store").PostAsync(StoreApi.Submissions, content, ct);
            if (!resp.IsSuccessStatusCode)
                return Problem(title: "FileStoringService отклонил запрос",
                    detail: await resp.Content.ReadAsStringAsync(ct), statusCode: 502);

            stored = (await resp.Content.ReadFromJsonAsync<StoredResponse>(ct))!;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return Problem(title: "FileStoringService недоступен",
                detail: "Файл не сохранён. " + ex.Message, statusCode: 503);
        }

        // Analyze: проверить
        try
        {
            var request = new AnalyzeSubmissionRequest(stored.SubmissionId, stored.FileId, stored.StudentName, stored.AssignmentId);
            var resp = await _factory.CreateClient("analysis").PostAsJsonAsync(AnalysisApi.Reports, request, ct);
            if (!resp.IsSuccessStatusCode)
                return Problem(title: "FileAnalysisService вернул ошибку",
                    detail: $"Файл сохранён (submissionId={stored.SubmissionId}), но анализ не выполнен: "
                            + await resp.Content.ReadAsStringAsync(ct), statusCode: 502);

            var report = (await resp.Content.ReadFromJsonAsync<BuildReportResponse>(ct))!;
            return Ok(new SubmissionResultResponse(stored, report));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return Problem(title: "FileAnalysisService недоступен",
                detail: $"Файл сохранён (submissionId={stored.SubmissionId}), но анализ не выполнен. " + ex.Message,
                statusCode: 503);
        }
    }

    // GET /assignments/{id}/reports?mode=all|latest|best
    [HttpGet("/assignments/{assignmentId}/reports")]
    public async Task<IActionResult> Reports(string assignmentId, [FromQuery] string mode = "all", CancellationToken ct = default)
    {
        var (reports, error) = await LoadReports(assignmentId, mode, ct);
        return error ?? Ok(reports);
    }
    
    // GET /assignments/{id}/reports/view?mode=all|latest|best: те же отчёты, но HTML-страницей с карточками
    [HttpGet("/assignments/{assignmentId}/reports/view")]
    public async Task<IActionResult> View(string assignmentId, [FromQuery] string mode = "all", CancellationToken ct = default)
    {
        var (reports, error) = await LoadReports(assignmentId, mode, ct);
        if (error is not null) return error;

        return Content(ReportHtmlRenderer.Render(assignmentId, reports!), "text/html; charset=utf-8");
    }
    
    // GET /submissions/{submissionId}/report: студент смотрит результат своей сдачи (JSON)
    [HttpGet("/submissions/{submissionId:guid}/report")]
    public async Task<IActionResult> GetReport(Guid submissionId, CancellationToken ct)
    {
        var (report, error) = await LoadReport(submissionId, ct);
        return error ?? Ok(report);
    }
    
    // GET /submissions/{submissionId}/report/view: карточка билда одной сдачи (HTML)
    [HttpGet("/submissions/{submissionId:guid}/report/view")]
    public async Task<IActionResult> ReportCard(Guid submissionId, CancellationToken ct)
    {
        var (report, error) = await LoadReport(submissionId, ct);
        if (error is not null) return error;

        return Content(ReportHtmlRenderer.RenderSingle(report!), "text/html; charset=utf-8");
    }
    
    private async Task<(List<BuildReportResponse>? Reports, IActionResult? Error)> LoadReports(
        string assignmentId, string mode, CancellationToken ct)
    {
        try
        {
            var url = $"/assignments/{Uri.EscapeDataString(assignmentId)}/reports?mode={mode}";
            var resp = await _factory.CreateClient("analysis").GetAsync(url, ct);
            if (!resp.IsSuccessStatusCode)
                return (null, Problem(title: "FileAnalysisService вернул ошибку", statusCode: 502));
            return (await resp.Content.ReadFromJsonAsync<List<BuildReportResponse>>(ct), null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return (null, Problem(title: "FileAnalysisService недоступен", detail: ex.Message, statusCode: 503));
        }
    }
    
    // Запрашивает у Analyze отчёт по одной сдаче; возвращает либо отчёт, либо готовую ошибку (404/502/503)
    private async Task<(BuildReportResponse? Report, IActionResult? Error)> LoadReport(
        Guid submissionId, CancellationToken ct)
    {
        try
        {
            var resp = await _factory.CreateClient("analysis")
                .GetAsync($"/submissions/{submissionId}/report", ct);
            if (resp.StatusCode == HttpStatusCode.NotFound)
                return (null, NotFound());
            if (!resp.IsSuccessStatusCode)
                return (null, Problem(title: "FileAnalysisService вернул ошибку", statusCode: 502));
            return (await resp.Content.ReadFromJsonAsync<BuildReportResponse>(ct), null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return (null, Problem(title: "FileAnalysisService недоступен", detail: ex.Message, statusCode: 503));
        }
    }
}