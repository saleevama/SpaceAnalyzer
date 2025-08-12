using SpaceAnalyzer.Models;
using SpaceAnalyzer.Services;

class Program
{
    private static string GetPath()
    {
        Console.Write("Введите путь к папке для сканирования: ");
        return Console.ReadLine();
    }
    static async Task Main(string[] args)
    {
        Console.WriteLine("Анализ дискового пространства");

        try
        {
            string folderPath;
            if (args.Length > 0)
            {
                folderPath = args[0];
            }
            else
            {
                folderPath = GetPath();
            }
            var scanner = new ScannerDirectory();
            List<FileData> files = await scanner.ScannerAsync(folderPath);

            if (files.Any())
            {
                var reporter = new ReportWriter();
                string reportPath = "report.csv";
                await reporter.WriteReportAsync(files, reportPath);
            }
            else
            {
                Console.WriteLine("В указанной папке файлы отсутствуют");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}