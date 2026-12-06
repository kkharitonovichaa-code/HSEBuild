namespace Contracts.Store;

public static class StoreApi
{
    public const string Submissions = "/submissions"; // POST
    public const string FileById = "/files/{fileId:guid}"; // GET
    public const string StudentNameField = "studentName";
    public const string AssignmentIdField = "assignmentId";
    public const string FileField = "file";
}