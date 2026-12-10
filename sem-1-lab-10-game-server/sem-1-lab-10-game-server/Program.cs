using System.Diagnostics;

namespace sem_1_lab_10_game_server
{
    public class Player
    {
        private const int MaxHealth = 100;
        public string Login { get; }
        public int Level { get; private set; }
        public int Health { get; private set; }
        public bool IsOnline { get; private set; }
        public Player(string login, int level, int health, bool isOnline)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new ArgumentException("Логин не может быть пустым");
            }
            if (level <= 0)
            {
                throw new ArgumentException("Уровень не может быть меньше либо равен нулю");
            }
            if (health < 0)
            {
                throw new ArgumentException("Здоровье не может быть меньше нуля");
            }
            if (health > MaxHealth)
            {
                throw new ArgumentException($"Здоровье не может быть больше {MaxHealth}");
            }
            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }
        public static Player Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new FormatException("Строка пуста");
            }
            string[] playerInfo = line.Split('|');
            if (playerInfo.Length != 4)
            {
                throw new FormatException("Неверный формат строки");
            }
            return new Player
                (
                playerInfo[0],
                int.Parse(playerInfo[1]),
                int.Parse(playerInfo[2]),
                bool.Parse(playerInfo[3])
                );
        }
        public void Connect()
        {
            if (IsOnline)
            {
                throw new InvalidOperationException("Игрок уже в сети");
            }
            IsOnline = true;
        }
        public void Disconnect()
        {
            if (!IsOnline)
            {
                throw new InvalidOperationException("Игрок уже не в сети");
            }
            IsOnline = false;
        }
        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }
            Health = Math.Max(0, Health - damage);

        }
        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество восполняемого здоровья не может быть отрицательным");
            }
            Health = Math.Min(MaxHealth, Health + amount);
        }
        public void LevelUp()
        {
            Level++;
        }
        public override string ToString()
        {
            string onlineOrNot = "";
            if (!IsOnline)
            {
                onlineOrNot = "Не";
            }
            return $"{Login}(HP: {Health}/{MaxHealth}, Ур: {Level},{onlineOrNot} В сети )";
        }

    }
    public class GameServer
    {
        private readonly List<Player> _players = new();
        private readonly Dictionary<string, Player> _playersByLogin = new();

        public void AddPlayer(Player player)
        {
            if (_playersByLogin.ContainsKey(player.Login))
            {
                throw new ArgumentException("Такой игрок уже существует");
            }
            _players.Add(player);
            _playersByLogin.Add(player.Login, player);
        }
        public void Connect(string login)
        {
            FindPlayerByDict(login).Connect();
        }
        public void Disconnect(string login)
        {
            FindPlayerByDict(login).Disconnect();
        }
        public Player FindPlayerByDict(string login)
        {
            if (!_playersByLogin.TryGetValue(login, out var player))
            {
                throw new ArgumentException("Такой игрок не найден");
            }
            return player;
        }
        public Player FindPlayerByList(string login)
        {
            foreach (var player in _players)
            {
                if (player.Login == login)
                {
                    return player;
                }
            }
            throw new ArgumentException("Такой игрок не найден");
        }
        public List<string> GetPlayersInfo()
        {
            List<string> playersList = new();
            foreach (var player in _players)
            {
                playersList.Add(player.ToString());
            }
            return playersList;
        }
        public void LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                AddPlayer(Player.Parse(line));
            }
        }
    }

    internal class Program
    {
        static Player CreateNewPlayerMenu()
        {
            Console.Write("Введите логин -> ");
            string login = Console.ReadLine();
            return new Player(login, 1, 100, true);
        }
        static void PlayerMenu(Player player)
        {

            while (true)
            {
                try
                {
                    Console.WriteLine($"{player.ToString()}\n1.Изменить характеристики игрока\n2.Отключить игрока\n3.Подключить игрока\n0.Назад");
                    var choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            ChangePlayerStatsMenu(player);
                            break;
                        case "2":
                            player.Disconnect();
                            Console.WriteLine("Успешно");
                            break;
                        case "3":
                            player.Connect();
                            Console.WriteLine("Успешно");
                            break;
                        case "0":
                            return;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        static void ChangePlayerStatsMenu(Player player)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine($"{player.ToString()}\n1.Получить урон\n2.Восстановить здоровье\n3.Поднять уровень\n0.Назад");
                    var choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Введите количество полученного урона -> ");
                            string damage = Console.ReadLine();
                            player.TakeDamage(int.Parse(damage));
                            break;
                        case "2":
                            Console.Write("Введите количество восстановленного здоровья -> ");
                            string heal = Console.ReadLine();
                            player.Heal(int.Parse(heal));
                            break;
                        case "3":
                            player.LevelUp();
                            Console.WriteLine("Уровень повышен");
                            break;
                        case "0":
                            return;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException )
                {
                    Console.WriteLine("Ошибка ввода");
                }
            }
        }
        static void SpeedTest(GameServer server)
        {
            Console.Write("Введите логин игрока для поиска->");
            string login = Console.ReadLine();
            const int iterations = 10000;
            var stopwatch1 = Stopwatch.StartNew();
            for (int i = 0; i <= iterations; i++)
            {
                server.FindPlayerByDict(login);
            }
            stopwatch1.Stop();
            var stopwatch2 = Stopwatch.StartNew();
            for (int i = 0; i <= iterations; i++)
            {
                server.FindPlayerByList(login);
            }
            stopwatch2.Stop();
            Console.WriteLine($"Поиск завершен, на это ушло:\nПо словарю: {stopwatch1.Elapsed.TotalMilliseconds} миллисекунд\nПо списку: {stopwatch2.Elapsed.TotalMilliseconds} миллисекунд");
        }

        static void Main(string[] args)
        {
            GameServer server = new();

            while (true)
            {
                try
                {
                    Console.WriteLine("Игровой сервер\n1.Вывести список всех игроков\n2.Загрузить игроков из файла\n3.Подключить нового игрока\n4.Найти игрока по логину\n5.Тест скорости\n0.Выход");
                    var choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            foreach (var line in server.GetPlayersInfo())
                            {
                                Console.WriteLine(line);
                            }
                            break;
                        case "2":
                            server.LoadFromFile("players.csv");
                            Console.WriteLine("Успешно");
                            break;
                        case "3":
                            server.AddPlayer(CreateNewPlayerMenu());
                            Console.WriteLine("Успешно");
                            break;
                        case "4":
                            Console.Write("Введите логин-> ");
                            string login = Console.ReadLine();
                            PlayerMenu(server.FindPlayerByDict(login));
                            break;
                        case "5":
                            SpeedTest(server);
                            break;
                        case "0":
                            return;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Файл не найден");
                }
            }

        }
    }
}
