namespace FileAnalysisService.Entities;

public class ReportEntity
{
    public Guid ReportId { get; set; }
    public Guid SubmissionId { get; set; }

    public string StudentName { get; set; } = string.Empty;
    public string AssignmentId { get; set; } = string.Empty;

    public bool Success { get; set; }
    public string Details { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}