using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution.Import;
using Replicator.Dtos.Import;

namespace Replicator.Services.Import;

/// <summary>
/// Реализует логику поиска и сортировки ZIP-архивов импорта в файловой системе.
/// </summary>
public partial class PackageFinderService(ILogger<PackageFinderService> logger): IPackageFinderService
{
    
    // Регулярное выражение для извлечения timestamp из имени файла
    private static readonly Regex PackageNameRegex = MyRegex();
    
    public List<PackageToProcessInfo> FindAndSortPackages(string directoryPath)
    {
        var packagesToProcess = new List<PackageToProcessInfo>();
        
        if (!Directory.Exists(directoryPath))
        {
            logger.LogWarning("Директория для поиска пакетов импорта не существует: {DirectoryPath}", directoryPath);
            return packagesToProcess;
        }
        
        var archivePaths = Directory.GetFiles(directoryPath, "*.zip");

        foreach (var path in archivePaths)
        {
            var fileName = Path.GetFileName(path);
            var match = PackageNameRegex.Match(fileName);
            if (match.Success)
            {
                var timestampStr = match.Groups["timestamp"].Value;
                if (DateTime.TryParseExact(timestampStr, "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture, DateTimeStyles.None, out var timestamp))
                {
                    packagesToProcess.Add(new PackageToProcessInfo { FilePath = path, Timestamp = timestamp, PackageName = fileName });
                }
                else
                {
                    logger.LogWarning("Не удалось распознать временную метку в имени файла: {FileName}", fileName);
                }
            }
            else
            {
                logger.LogWarning("Файл имеет некорректный формат имени и будет проигнорирован: {FileName}", fileName);
            }
        }
        
        // Сортируем пакеты по временной метке, от старых к новым.
        return packagesToProcess.OrderBy(p => p.Timestamp).ToList();
    }

    [GeneratedRegex(@".+-(?<timestamp>\d{17})\.zip$", RegexOptions.Compiled)]
    private static partial Regex MyRegex();
}