using System;

class Program
{
    public delegate bool Validator(string text);

    static Validator GetValidator(int minLength)
    {
        return text => text.Length >= minLength;
    }

    static void Main()
    {
        Validator passwordValidator = GetValidator(8);
        Validator loginValidator = GetValidator(3);


        Console.Write("Введiть логiн: ");
        string login = Console.ReadLine();

        Console.Write("Введiть пароль: ");
        string password = Console.ReadLine();

        Console.WriteLine("\n=== Результати перевiрки ===");

        if (loginValidator(login))
        {
            Console.WriteLine("Логiн коректний (не менше 3 символiв)");
        }
        else
        {
            Console.WriteLine("Логiн занадто короткий");
        }

        if (passwordValidator(password))
        {
            Console.WriteLine("Пароль коректний (не менше 8 символiв)");
        }
        else
        {
            Console.WriteLine("Пароль занадто короткий");
        }
    }
}