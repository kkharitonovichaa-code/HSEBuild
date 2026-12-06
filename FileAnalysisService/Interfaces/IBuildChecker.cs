namespace FileAnalysisService.Interfaces;
public record CheckResult(bool Success, string Details);

// проверка
public interface IBuildChecker
{
    CheckResult Check(Stream fileStream);
}