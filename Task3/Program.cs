using System;
using System.IO;

class Program
{
    static void Main()
    {
        string folderPath = @"C:\Users\User\source\repos\hvhyamada\oop";

        // Перевірка існування папки
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine("Папка не знайдена!");
            return;
        }

        string largestFilePath = "";
        long largestFileSize = 0;

        // Отримуємо всі файли з підпапками
        string[] files = Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories);

        foreach (string file in files)
        {
            FileInfo info = new FileInfo(file);

            if (info.Length > largestFileSize)
            {
                largestFileSize = info.Length;
                largestFilePath = info.FullName;
            }
        }

        // Виведення результату
        if (largestFilePath != "")
        {
            FileInfo largestFile = new FileInfo(largestFilePath);

            Console.WriteLine("Найбільший файл:");
            Console.WriteLine($"Name: {largestFile.Name}");
            Console.WriteLine($"Size: {largestFile.Length} bytes");
            Console.WriteLine($"Path: {largestFile.FullName}");
        }
        else
        {
            Console.WriteLine("У папці немає файлів.");
        }
    }
}