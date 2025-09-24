using Microsoft.Extensions.Logging;

namespace Replicator.Common.Helpers;

public static class DirectoryWorker
{
    public static void CreateFolder(string path)
    {
        if (Directory.Exists(path))
        {
            Console.WriteLine($"Папка {path} уже существует");
            return;
        }
        Directory.CreateDirectory(path);
        Console.WriteLine($"Создана папка {path}");
    }
}