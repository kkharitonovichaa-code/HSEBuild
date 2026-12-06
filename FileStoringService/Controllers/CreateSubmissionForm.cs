using Contracts.Store;
using Microsoft.AspNetCore.Mvc;

namespace FileStoringService.Controllers;

public class CreateSubmissionForm // какие данные мы ожидаем получить от студента
{
    [FromForm(Name = StoreApi.StudentNameField)]
    public string? StudentName { get; set; }

    [FromForm(Name = StoreApi.AssignmentIdField)]
    public string? AssignmentId { get; set; }

    [FromForm(Name = StoreApi.FileField)]
    public IFormFile? File { get; set; }
}