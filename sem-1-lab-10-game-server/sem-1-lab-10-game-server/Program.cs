using System.Diagnostics;
using System.Text;

public class Player
{
    public string Login { get; private set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public bool IsOnline { get; set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.", nameof(login));  
        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }
    public override string ToString()
    {
        var status = IsOnline ? "Online" : "Offline";
        return $"{Login,-14} | Lvl: {Level,3} | HP: {Health,4} | {status}";
    }
}

public class GameServer
{
    private readonly List<Player> _playerList = new();
    private readonly Dictionary<string, Player> _playerMap = new(StringComparer.Ordinal);

    public static GameServer Load(string filePath)
    {
        var server = new GameServer();
        server.LoadFromCsv(filePath);
        return server;
    }
    public bool ConnectPlayer(string login, int level = 1, int health = 100)
    {
        if (string.IsNullOrWhiteSpace(login))
            return false;

        login = login.Trim();

        if (_playerMap.TryGetValue(login, out var existingPlayer))
        {
            if (existingPlayer.IsOnline)
                return false;

            existingPlayer.IsOnline = true;
            return true;
        }

        var player = new Player(login, level, health, isOnline: true);
        _playerMap.Add(login, player);
        _playerList.Add(player);
        return true;
    }
    public bool DisconnectPlayer(string login)
    {
        if (!_playerMap.TryGetValue(login, out var player) || !player.IsOnline)
            return false;

        player.IsOnline = false;

        foreach (var room in _rooms.Values)
            room.RemovePlayer(login);

        return true;
    }
    public IReadOnlyList<Player> GetAllPlayers() => _playerList;

    public Player? FindByLogin(string login) => FindByLoginDictionary(login);

    public Player? FindByLoginDictionary(string login)
    {
        _playerMap.TryGetValue(login, out var player);
        return player;
    }

    public Player? FindByLoginList(string login)
    {
        foreach (var player in _playerList)
        {
            if (player.Login == login)
                return player;
        }
        return null;
    }

    public bool UpdateStats(string login, int newLevel, int newHealth)
    {
        if (!_playerMap.TryGetValue(login, out var player))
            return false;

        player.Level = newLevel;
        player.Health = newHealth;
        return true;
    }

    public int LoadFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
            return 0;

        int loaded = 0;
        foreach (var rawLine in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(rawLine))
                continue;

            var parts = rawLine.Split('|');
            if (parts.Length != 4)
                continue;

            var login = parts[0].Trim();
            if (_playerMap.ContainsKey(login))
                continue;

            if (!int.TryParse(parts[1], out int level) ||
                !int.TryParse(parts[2], out int health) ||
                !bool.TryParse(parts[3], out bool isOnline))
            {
                continue;
            }

            var player = new Player(login, level, health, isOnline);
            _playerMap.Add(login, player);
            _playerList.Add(player);
            loaded++;
        }

        return loaded;
    }

    public static void GenerateTestCsv(string filePath, int count = 10000)
    {
        var random = new Random();
        using var writer = new StreamWriter(filePath, append: false);

        for (int i = 1; i <= count; i++)
        {
            var login = $"Player{i:D5}";
            var level = random.Next(1, 101);
            var health = random.Next(1, 1001);
            var isOnline = random.Next(0, 2) == 1 ? "true" : "false";

            writer.WriteLine($"{login}|{level}|{health}|{isOnline}");
        }
    }
    public (double ListMs, double DictionaryMs) BenchmarkSearch(string targetLogin, int iterations = 10000)
    {
        _ = FindByLoginList(targetLogin);
        _ = FindByLoginDictionary(targetLogin);

        var swList = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            _ = FindByLoginList(targetLogin);
        }
        swList.Stop();

        var swDict = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            _ = FindByLoginDictionary(targetLogin);
        }
        swDict.Stop();

        return (swList.Elapsed.TotalMilliseconds, swDict.Elapsed.TotalMilliseconds);
    }
}

internal class Program
{
    private const string CsvFileName = "players.csv";

    private static void Main()
    {
        var server = new GameServer();

        if (!File.Exists(CsvFileName))
        {
            Console.WriteLine($"Файл {CsvFileName} не найден.");
        }
        else
        {
            int loaded = server.LoadFromCsv(CsvFileName);
            Console.WriteLine($"Загружено игроков из {CsvFileName}: {loaded}");
        }

        Console.WriteLine();

        while (true)
        {
            PrintMenu();
            Console.Write("Выберите действие: ");
            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    HandleConnect(server);
                    break;
                case "2":
                    HandleDisconnect(server);
                    break;
                case "3":
                    HandleShowAll(server);
                    break;
                case "4":
                    HandleFind(server);
                    break;
                case "5":
                    HandleUpdateStats(server);
                    break;
                case "6":
                    HandleShowInfo(server);
                    break;
                case "7":
                    HandleBenchmark(server);
                    break;
                case "0":
                    Console.WriteLine("Остановка сервера...");
                    return;
                default:
                    Console.WriteLine("Неизвестная команда.\n");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== МЕНЮ СЕРВЕРА ===");
        Console.WriteLine("1 - Подключить игрока");
        Console.WriteLine("2 - Отключить игрока");
        Console.WriteLine("3 - Показать всех игроков");
        Console.WriteLine("4 - Найти игрока");
        Console.WriteLine("5 - Изменить характеристики");
        Console.WriteLine("6 - Показать информацию об игроке");
        Console.WriteLine("7 - Тест производительности (List vs Dictionary)");
        Console.WriteLine("0 - Выход");
    }
}