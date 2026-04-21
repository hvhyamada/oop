using System;

class Program
{
    public delegate bool FilterPredicate(int number);

    static void FilterArray(int[] numbers, FilterPredicate predicate)
    {
        foreach (int num in numbers)
        {
            if (predicate(num))
            {
                Console.Write(num + " ");
            }
        }
        Console.WriteLine();
    }

    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.Write("Парнi числа: ");
        FilterArray(numbers, IsEven);

        Console.Write("Числа > 5: ");
        FilterArray(numbers, IsGreaterThanFive);

        Console.Write("Непарнi числа: ");
        FilterArray(numbers, n => n % 2 != 0);
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static bool IsGreaterThanFive(int number)
    {
        return number > 5;
    }
}