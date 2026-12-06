using FileAnalysisService.Entities;

namespace FileAnalysisService.Interfaces;

//хранилище отчетов
public interface IReportRepository
{
    Task AddAsync(ReportEntity report);
    Task<List<ReportEntity>> GetByAssignmentAsync(string assignmentId);
    Task<ReportEntity?> GetBySubmissionIdAsync(Guid submissionId);
}