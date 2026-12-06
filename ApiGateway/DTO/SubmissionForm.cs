namespace ApiGateway.DTO;

public class SubmissionForm
{
    public string? StudentName { get; set; }
    public string? AssignmentId { get; set; }
    public IFormFile? File { get; set; }
}