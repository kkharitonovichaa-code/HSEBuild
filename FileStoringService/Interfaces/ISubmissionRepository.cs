using FileStoringService.Entities;

namespace FileStoringService.Interfaces;

public interface ISubmissionRepository
{
    Task AddAsync(SubmissionEntity submission);
    Task<SubmissionEntity?> GetByFileIdAsync(Guid fileId);
}