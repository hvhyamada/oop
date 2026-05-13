using System;

namespace SmartHomeObserver
{
    class TemperatureSensor
    {
        private int _temperature;

        public event Action<int> TemperatureChanged;

        public void SetTemperature(int temperature)
        {
            _temperature = temperature;

            Console.WriteLine($"\n[Sensor] Нова температура: {_temperature}°C");

            TemperatureChanged?.Invoke(_temperature);
        }
    }

    class Display
    {
        public void ShowTemperature(int temperature)
        {
            Console.WriteLine($"[Display] Поточна температура: {temperature}°C");
        }
    }

    class AirConditioner
    {
        public void ReactToTemperature(int temperature)
        {
            if (temperature < 17)
            {
                Console.WriteLine("[AirConditioner] Увімкнено ОБІГРІВ");
            }
            else if (temperature > 25)
            {
                Console.WriteLine("[AirConditioner] Увімкнено ОХОЛОДЖЕННЯ");
            }
            else
            {
                Console.WriteLine("[AirConditioner] Кондиціонер ВИМКНЕНО");
            }
        }
    }

    class SecuritySystem
    {
        public void CheckTemperature(int temperature)
        {
            if (temperature > 40)
            {
                Console.WriteLine("[Security] НЕБЕЗПЕКА: Перегрів системи!");
            }
            else if (temperature < 5)
            {
                Console.WriteLine("[Security] УВАГА: Ризик замерзання систем!");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TemperatureSensor sensor = new TemperatureSensor();

            Display display = new Display();
            AirConditioner airConditioner = new AirConditioner();
            SecuritySystem security = new SecuritySystem();

            sensor.TemperatureChanged += display.ShowTemperature;
            sensor.TemperatureChanged += airConditioner.ReactToTemperature;
            sensor.TemperatureChanged += security.CheckTemperature;

            sensor.SetTemperature(2);
            sensor.SetTemperature(15);
            sensor.SetTemperature(22);
            sensor.SetTemperature(30);
            sensor.SetTemperature(45);

            Console.ReadKey();
        }
    }
}