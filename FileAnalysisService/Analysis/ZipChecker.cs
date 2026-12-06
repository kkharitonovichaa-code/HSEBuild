using System.IO.Compression; // работа с архивами
using FileAnalysisService.Interfaces;

namespace FileAnalysisService.Analysis;

public class ZipChecker : IBuildChecker
{
    public CheckResult Check(Stream fileStream)
    {
        // Правило 1: файл не пустой
        if (fileStream.Length == 0)
            return new CheckResult(false, "Пустой файл");

        // Правило 2: это zip-архив
        ZipArchive archive;
        try
        {
            archive = new ZipArchive(fileStream, ZipArchiveMode.Read, leaveOpen: true);
        }
        catch (InvalidDataException)
        {
            return new CheckResult(false, "Не zip-архив");
        }
        using (archive)
        {
            var names = archive.Entries.Select(e => e.FullName).ToList();
            // Правило 3: есть файл проекта
            var hasProject = names.Any(n => n.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".sln", StringComparison.OrdinalIgnoreCase));
            if (!hasProject)
                return new CheckResult(false, "В архиве нет файла .csproj или .sln");

            // Правило 4: есть исходники
            var hasSource = names.Any(n => n.EndsWith(".cs", StringComparison.OrdinalIgnoreCase));
            if (!hasSource)
                return new CheckResult(false, "В архиве нет исходников .cs");

            // всё в порядке, проверка пройдена
            return new CheckResult(true, "Структура проекта корректна");
        }
    }
}