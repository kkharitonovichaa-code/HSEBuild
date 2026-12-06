namespace FileStoringService.Entities;

public class SubmissionEntity
{
    public Guid SubmissionId { get; set; }
    public Guid FileId { get; set; }

    public string StudentName { get; set; } = string.Empty;
    public string AssignmentId { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;
    public long SizeBytes { get; set; } 
    public DateTime SubmittedAt { get; set; }
    public string StoragePath { get; set; } = string.Empty;
}