using SpaceAnalyzer.Models;
using SpaceAnalyzer.Services;
using System.Collections.Concurrent;

public class ScannerDirectory : IScannerDirectory
{
    public async Task<List<FileData>> ScannerAsync(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            throw new ArgumentException("Путь не может быть пустым");

        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException("Несуществующая папка");

        var files = new ConcurrentBag<FileData>(); 

        try
        {
            await Task.Run(() => ScanDirectory(folder, files));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        return files.ToList(); 
    }

    private void ScanDirectory(string currentDirectory, ConcurrentBag<FileData> files)
    {
        try
        {
            // Параллельная обработка файлов в текущей папке
            Parallel.ForEach(Directory.GetFiles(currentDirectory), pathToFile =>
            {
                try
                {
                    var fileInfo = new FileInfo(pathToFile);
                    files.Add(new FileData(
                        pathToFile,
                        fileInfo.Extension,
                        fileInfo.Length,
                        fileInfo.CreationTime
                    ));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка обработки файла {pathToFile}: {ex.Message}");
                }
            });

            // Параллельный рекурсивный обход подпапок
            Parallel.ForEach(Directory.GetDirectories(currentDirectory), subDirectory =>
            {
                ScanDirectory(subDirectory, files); // Рекурсивный вызов в другом потоке
            });
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Нет доступа к {currentDirectory}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при сканировании {currentDirectory}: {ex.Message}");
        }
    }
}