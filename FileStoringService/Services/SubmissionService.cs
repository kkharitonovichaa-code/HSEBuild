using Contracts.Store;
using FileStoringService.Entities;
using FileStoringService.Interfaces;

namespace FileStoringService.Services;

// Бизнес-логика Store: сохраняет файл, фиксирует сдачу и возвращает результат
public class SubmissionService
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IFileStorage _fileStorage;

    public SubmissionService(ISubmissionRepository submissionRepository, IFileStorage fileStorage)
    {
        _submissionRepository = submissionRepository;
        _fileStorage = fileStorage;
    }

    public async Task<StoredResponse> CreateSubmissionAsync(string studentName, string assignmentId, IFormFile file)
    {
        var submissionId = Guid.NewGuid();
        var fileId = Guid.NewGuid();
        
        var storagePath = await _fileStorage.SaveAsync(file, fileId);
        
        var submission = new SubmissionEntity
        {
            SubmissionId = submissionId,
            FileId = fileId,
            StudentName = studentName,
            AssignmentId = assignmentId,
            FileName = file.FileName,
            SizeBytes = file.Length,
            SubmittedAt = DateTime.UtcNow,
            StoragePath = storagePath
        };

        await _submissionRepository.AddAsync(submission);

        return new StoredResponse(
            submissionId,
            fileId,
            studentName,
            assignmentId,
            file.FileName,
            file.Length,
            submission.SubmittedAt);
    }
}