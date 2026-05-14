using System;
using System.IO;

namespace PD25_Task1
{
    class Program
    {
        delegate string TextOperation(string text);

        static void Main(string[] args)
        {
            string inputFile = "textPD25.txt";
            string outputFile = "resultPD25.txt";

            File.WriteAllText(outputFile, "");

            ProcessFile(inputFile, outputFile, ToUpperCase);
            ProcessFile(inputFile, outputFile, CountCharacters);
            ProcessFile(inputFile, outputFile, CountWords);

            Console.WriteLine("Операції виконано. Результат записано у файл.");
        }

        static void ProcessFile(string inputPath, string outputPath, TextOperation operation)
        {
            string[] lines = File.ReadAllLines(inputPath);

            using (StreamWriter writer = new StreamWriter(outputPath, true))
            {
                writer.WriteLine("=== Результат операції: " + operation.Method.Name + " ===");

                foreach (string line in lines)
                {
                    string result = operation(line);
                    writer.WriteLine(result);
                }

                writer.WriteLine();
            }
        }

        static string ToUpperCase(string text)
        {
            return text.ToUpper();
        }

        static string CountCharacters(string text)
        {
            return $"Рядок: \"{text}\" | Кількість символів: {text.Length}";
        }

        static string CountWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return $"Рядок: \"{text}\" | Кількість слів: {words.Length}";
        }
    }
}