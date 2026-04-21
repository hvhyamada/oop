using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Func<double, double, double> add = (a, b) => a + b;
        Func<double, double, double> subtract = (a, b) => a - b;
        Func<double, double, double> multiply = (a, b) => a * b;
        Func<double, double, double> divide = (a, b) => a / b;

        double x = 10;
        double y = 5;

        Console.WriteLine("=== Математичнi операцii ===");
        Console.WriteLine("Додавання: " + add(x, y));
        Console.WriteLine("Вiднiмання: " + subtract(x, y));
        Console.WriteLine("Множення: " + multiply(x, y));
        Console.WriteLine("Дiлення: " + divide(x, y));



        List<string> students = new List<string>
        {
            "Андрiй",
            "Олена",
            "Олександр",
            "Марiя",
            "Анна",
            "Іван"
        };

        Console.WriteLine("\n=== Пошук iмен на лiтеру 'А' ===");

        Predicate<string> startsWithA = name => name.StartsWith("А");
        List<string> result = students.FindAll(startsWithA);

        foreach (var name in result)
        {
            Console.WriteLine(name);
        }
    }
}