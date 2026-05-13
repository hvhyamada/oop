using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Вкажіть шлях: analyzer.exe <path>");
            return;
        }

        string path = args[0];

        if (!Directory.Exists(path))
        {
            Console.WriteLine("Папка не знайдена!");
            return;
        }

        int folderCount = 0;
        int fileCount = 0;
        long totalSize = 0;

        string largestFileName = "";
        long largestFileSize = 0;

        try
        {
            // Підпапки
            string[] folders = Directory.GetDirectories(path, "*", SearchOption.AllDirectories);
            folderCount = folders.Length;

            // Файли
            string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            fileCount = files.Length;

            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);

                totalSize += info.Length;

                if (info.Length > largestFileSize)
                {
                    largestFileSize = info.Length;
                    largestFileName = info.Name;
                }
            }

            Console.WriteLine("=== ANALYZER REPORT ===");
            Console.WriteLine($"Folders: {folderCount}");
            Console.WriteLine($"Files: {fileCount}");
            Console.WriteLine($"Total size: {FormatSize(totalSize)}");
            Console.WriteLine($"Largest file: {largestFileName}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає доступу до деяких папок.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

    static string FormatSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;

        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }
}