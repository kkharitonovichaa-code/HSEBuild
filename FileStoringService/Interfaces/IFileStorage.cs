namespace FileStoringService.Interfaces;

public interface IFileStorage
{
    Task<string> SaveAsync(IFormFile file, Guid fileId);
    Stream? OpenRead(Guid fileId);
}