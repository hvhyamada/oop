using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputFile = "story.txt";
        string outputFile = "report.txt";

        int lineCount = 0;
        int wordCount = 0;
        int charCount = 0;

        using (StreamReader reader = new StreamReader(inputFile))
        {
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                lineCount++;

                // Рахуємо символи
                charCount += line.Length;

                // Рахуємо слова
                string[] words = line.Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                wordCount += words.Length;
            }
        }

        using (StreamWriter writer = new StreamWriter(outputFile))
        {
            writer.WriteLine($"Кількість рядків: {lineCount}");
            writer.WriteLine($"Кількість слів: {wordCount}");
            writer.WriteLine($"Кількість символів: {charCount}");
        }

        Console.WriteLine("Аналіз завершено. Результат записано у report.txt");
    }
}