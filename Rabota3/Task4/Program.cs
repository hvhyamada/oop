using System;
using System.IO;

class Program
{
    static int deletedFiles = 0;
    static long deletedSize = 0;

    static void Main()
    {
        string cachePath = @"C:\Users\User\Desktop\Phantom";

        if (!Directory.Exists(cachePath))
        {
            Console.WriteLine("Папка не знайдена!");
            return;
        }

        ClearCache(cachePath);

        Console.WriteLine("Очищення завершено.");
        Console.WriteLine($"Видалено файлів: {deletedFiles}");
        Console.WriteLine($"Звільнено місця: {deletedSize} байт");
    }

    static void ClearCache(string path)
    {
        // Видалення файлів
        string[] files = Directory.GetFiles(path);

        foreach (string file in files)
        {
            FileInfo info = new FileInfo(file);

            deletedSize += info.Length;
            deletedFiles++;

            File.Delete(file);
        }

        // Рекурсивний обхід підпапок
        string[] directories = Directory.GetDirectories(path);

        foreach (string dir in directories)
        {
            ClearCache(dir);
        }
    }
}