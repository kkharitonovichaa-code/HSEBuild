namespace Contracts.Analysis;

public record BuildReportResponse(
    Guid ReportId,
    Guid SubmissionId,
    string AssignmentId,
    string StudentName,
    bool Success,
    string Details,
    DateTime CreatedAt);