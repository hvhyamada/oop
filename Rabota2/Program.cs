using System;

class Program
{
    public delegate void NotificationHandler(string message);

    public static void SendEmail(string message)
    {
        Console.WriteLine($"Email надiслано: {message}");
    }

    public static void SendSMS(string message)
    {
        Console.WriteLine($"SMS надiслано: {message}");
    }

    static void Main(string[] args)
    {
        NotificationHandler notify = null;

        notify += SendEmail;
        notify += SendSMS;

        notify("Привiт! Це сповiщення.");
    }
}