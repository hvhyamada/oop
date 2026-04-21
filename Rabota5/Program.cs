using System;

class Logger
{
    public Action<string> LogHandler;

    public void Log(string message)
    {
        if (LogHandler != null)
        {
            LogHandler(message);
        }
    }
}

class Program
{
    static void Main()
    {
        Logger logger = new Logger();

        logger.LogHandler = msg => Console.WriteLine("Лог: " + msg);

        Console.WriteLine("=== Звичайний режим ===");
        logger.Log("Перше повiдомлення");
        logger.Log("Друге повiдомлення");

        logger.LogHandler = msg => Console.WriteLine("ЛОГ: " + msg.ToUpper());

        Console.WriteLine("\n=== Режим ВЕРХНЬОГО РЕЄСТРУ ===");
        logger.Log("Третє повiдомлення");
        logger.Log("Четверте повiдомлення");
    }
}