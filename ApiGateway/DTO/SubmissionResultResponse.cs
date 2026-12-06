using Contracts.Analysis;
using Contracts.Store;

namespace ApiGateway.DTO;

// Ответ Gateway клиенту: итог всей сдачи
public record SubmissionResultResponse(StoredResponse Submission, BuildReportResponse Report);