using System;
using System.IO;

namespace PD25_Task2
{
    class MessagePublisher
    {
        public event Action<string> MessageSent;
        public void Send(string message)
        {
            Console.WriteLine("Повідомлення відправлено: " + message);

            MessageSent?.Invoke(message);
        }
    }

    class FileLogger
    {
        private string logFile = "logPD25.txt";

 
        public void Subscribe(MessagePublisher publisher)
        {
            publisher.MessageSent += WriteToFile;
        }

        private void WriteToFile(string message)
        {
            string logMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";

            File.AppendAllText(logFile, logMessage + Environment.NewLine);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger();

            // Підписка logger на event
            logger.Subscribe(publisher);

            // Введення 4 повідомлень
            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"Введіть повідомлення {i}: ");
                string text = Console.ReadLine();

                publisher.Send(text);
            }

            Console.WriteLine("Усі повідомлення записані у logPD2X.txt");
        }
    }
}