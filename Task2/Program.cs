using System;

namespace GameObserver
{
    // Гравець
    class Player
    {
        public int HP { get; private set; }

        // Подія отримання урону
        public event Action<int, int> DamageTaken;
        // damage, currentHP

        public Player(int hp)
        {
            HP = hp;
        }

        public void TakeDamage(int damage)
        {
            HP -= damage;

            if (HP < 0)
                HP = 0;

            Console.WriteLine($"\n[Player] Отримано {damage} урону");

            // Виклик події
            DamageTaken?.Invoke(damage, HP);
        }
    }

    // UI панель HP
    class UIHealthBar
    {
        public void UpdateHealth(int damage, int currentHP)
        {
            Console.WriteLine($"[UI] Поточне HP: {currentHP}");
        }
    }

    // Звукова система
    class SoundSystem
    {
        public void PlaySounds(int damage, int currentHP)
        {
            Console.WriteLine("[Sound] Відтворення звуку отримання урону");

            if (currentHP <= 20 && currentHP > 0)
            {
                Console.WriteLine("[Sound] КРИТИЧНИЙ СТАН!");
            }
        }
    }

    // Система досягнень
    class AchievementSystem
    {
        private bool halfHealthUnlocked = false;
        private bool firstDeathUnlocked = false;

        public void CheckAchievements(int damage, int currentHP)
        {
            if (currentHP <= 50 && !halfHealthUnlocked)
            {
                Console.WriteLine("[Achievement] Досягнення отримано: Half Health");
                halfHealthUnlocked = true;
            }

            if (currentHP <= 0 && !firstDeathUnlocked)
            {
                Console.WriteLine("[Achievement] Досягнення отримано: First Death");
                firstDeathUnlocked = true;
            }
        }
    }

    // Логер
    class GameLogger
    {
        public void LogDamage(int damage, int currentHP)
        {
            Console.WriteLine($"[Logger] Damage: {damage}, Current HP: {currentHP}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Створення гравця
            Player player = new Player(100);

            // Створення систем
            UIHealthBar ui = new UIHealthBar();
            SoundSystem sound = new SoundSystem();
            AchievementSystem achievements = new AchievementSystem();
            GameLogger logger = new GameLogger();

            // Підписка на подію
            player.DamageTaken += ui.UpdateHealth;
            player.DamageTaken += sound.PlaySounds;
            player.DamageTaken += achievements.CheckAchievements;
            player.DamageTaken += logger.LogDamage;

            // Нанесення урону
            player.TakeDamage(20);
            player.TakeDamage(35);
            player.TakeDamage(25);
            player.TakeDamage(30);

            Console.ReadKey();
        }
    }
}