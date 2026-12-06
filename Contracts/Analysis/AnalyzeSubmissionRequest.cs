namespace Contracts.Analysis;

public record AnalyzeSubmissionRequest(
    Guid SubmissionId,
    Guid FileId,
    string StudentName,
    string AssignmentId);