using Contracts.Store;
using FileStoringService.Interfaces;
using FileStoringService.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileStoringService.Controllers;

[ApiController]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _service;
    private readonly ISubmissionRepository _repository;
    private readonly IFileStorage _storage;

    public SubmissionsController(SubmissionService service, ISubmissionRepository repository, IFileStorage storage)
    {
        _service = service;
        _repository = repository;
        _storage = storage;
    }

    // POST /submissions
    [HttpPost(StoreApi.Submissions)]
    public async Task<IActionResult> Create([FromForm] CreateSubmissionForm form)
    {
        if (string.IsNullOrWhiteSpace(form.StudentName))
            ModelState.AddModelError(StoreApi.StudentNameField, "Укажите имя студента");
        if (string.IsNullOrWhiteSpace(form.AssignmentId))
            ModelState.AddModelError(StoreApi.AssignmentIdField, "Укажите задание");
        if (form.File is null)
            ModelState.AddModelError(StoreApi.FileField, "Приложите файл");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);   // 400 со списком ошибок по полям

        var response = await _service.CreateSubmissionAsync(form.StudentName!, form.AssignmentId!, form.File!);
        return Ok(response);
    }

    // GET /files/{fileId}
    [HttpGet(StoreApi.FileById)]
    public async Task<IActionResult> GetFile(Guid fileId)
    {
        var submission = await _repository.GetByFileIdAsync(fileId);
        var stream = _storage.OpenRead(fileId);

        if (submission is null || stream is null)
        {
            stream?.Dispose();
            return NotFound();
        }
        return File(stream, "application/octet-stream", submission.FileName);
    }

}