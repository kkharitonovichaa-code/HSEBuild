namespace Contracts.Store;

public record StoredResponse(
    Guid SubmissionId,
    Guid FileId,
    string StudentName,
    string AssignmentId,
    string FileName,
    long SizeBytes,
    DateTime SubmittedAt);