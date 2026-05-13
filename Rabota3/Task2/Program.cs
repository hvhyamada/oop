using System;
using System.IO;

class Program
{
    static void Main()
    {
        string path = @"C:\Users\User\source\repos\hvhyamada\oop";

        // Перевірка існування папки
        if (!Directory.Exists(path))
        {
            Console.WriteLine("Папка не знайдена!");
            return;
        }

        Console.WriteLine("=== ПІДПАПКИ ===");

        // Виведення підпапок
        string[] directories = Directory.GetDirectories(path);

        foreach (string dir in directories)
        {
            Console.WriteLine(dir);
        }

        Console.WriteLine("\n=== ФАЙЛИ ===");

        // Виведення файлів
        string[] files = Directory.GetFiles(path);

        foreach (string file in files)
        {
            FileInfo info = new FileInfo(file);

            Console.WriteLine($"Назва: {info.Name}");
            Console.WriteLine($"Розмір: {info.Length} байт");
            Console.WriteLine($"Дата створення: {info.CreationTime}");
            Console.WriteLine(new string('-', 30));
        }
    }
}