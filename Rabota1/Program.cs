using System;

class Program
{
    public delegate double MathOperation(double a, double b);

    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static double Multiply(double a, double b)
    {
        return a * b;
    }

    public static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Дiлення на нуль!");
            return 0;
        }
        return a / b;
    }

    static void Main(string[] args)
    {
        MathOperation operation;

        double x = 10;
        double y = 5;

        operation = Add;
        Console.WriteLine($"Додання: {operation(x, y)}");

        operation = Subtract;
        Console.WriteLine($"Вiднiмання: {operation(x, y)}");

        operation = Multiply;
        Console.WriteLine($"Множення: {operation(x, y)}");

        operation = Divide;
        Console.WriteLine($"Дiлення: {operation(x, y)}");

        Console.ReadLine();
    }
}

