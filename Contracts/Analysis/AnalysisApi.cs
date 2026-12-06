namespace Contracts.Analysis;

public static class AnalysisApi
{
    public const string Reports = "/reports";
    public const string ReportsByAssignment = "/assignments/{assignmentId}/reports";
    public const string ReportBySubmission = "/submissions/{submissionId:guid}/report";
}