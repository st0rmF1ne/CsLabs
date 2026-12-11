#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым.", nameof(login));
        if (!AreValidStats(level, health))
            throw new ArgumentOutOfRangeException(nameof(level), "Недопустимые характеристики.");

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public static bool AreValidStats(int level, int health) => level >= 1 && health >= 0;

    public void Connect() => IsOnline = true;

    public void Disconnect() => IsOnline = false;

    public bool SetStats(int level, int health)
    {
        if (!AreValidStats(level, health))
            return false;

        Level = level;
        Health = health;
        return true;
    }

    public override string ToString()
    {
        var status = IsOnline ? "Online" : "Offline";
        return $"{Login,-14} | Lvl: {Level,3} | HP: {Health,4} | {status}";
    }
}

public class GameServer
{
    // Список хранит порядок игроков, словарь нужен для быстрого поиска по логину.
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

            existingPlayer.Connect();
            return true;
        }

        // Символ '|' разделяет поля в файле, поэтому в логине он запрещён.
        if (login.Contains('|') || !Player.AreValidStats(level, health))
            return false;

        AddPlayer(new Player(login, level, health, isOnline: true));
        return true;
    }

    public bool DisconnectPlayer(string login)
    {
        var player = FindByLogin(login);
        if (player == null || !player.IsOnline)
            return false;

        player.Disconnect();
        return true;
    }

    public IReadOnlyList<Player> GetAllPlayers() => _playerList.AsReadOnly();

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
        var player = FindByLogin(login);
        return player != null && player.SetStats(newLevel, newHealth);
    }

    public int LoadFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
            return 0;

        int loaded = 0;
        foreach (var line in File.ReadLines(filePath, Encoding.UTF8))
        {
            var parts = line.Split('|');
            if (parts.Length != 4)
                continue;

            var login = parts[0].Trim();
            if (login.Length == 0 || _playerMap.ContainsKey(login))
                continue;

            if (!int.TryParse(parts[1], out int level) ||
                !int.TryParse(parts[2], out int health) ||
                !bool.TryParse(parts[3], out bool isOnline) ||
                !Player.AreValidStats(level, health))
            {
                continue;
            }

            AddPlayer(new Player(login, level, health, isOnline));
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
            var isOnline = random.Next(0, 2) == 1 ? "true" : "false";
            writer.WriteLine($"Player{i:D5}|{random.Next(1, 101)}|{random.Next(1, 1001)}|{isOnline}");
        }
    }

    public (double ListMs, double DictionaryMs) BenchmarkSearch(string targetLogin, int iterations = 10000)
    {
        // Прогрев, чтобы JIT-компиляция не попала в замер.
        _ = FindByLoginList(targetLogin);
        _ = FindByLoginDictionary(targetLogin);

        var swList = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
            _ = FindByLoginList(targetLogin);
        swList.Stop();

        var swDict = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
            _ = FindByLoginDictionary(targetLogin);
        swDict.Stop();

        return (swList.Elapsed.TotalMilliseconds, swDict.Elapsed.TotalMilliseconds);
    }

    // Единственное место добавления: обе коллекции всегда согласованы.
    private void AddPlayer(Player player)
    {
        _playerMap.Add(player.Login, player);
        _playerList.Add(player);
    }
}

internal class Program
{
    private const string CsvFileName = "players.csv";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var server = new GameServer();

        if (!File.Exists(CsvFileName))
        {
            Console.WriteLine($"Файл {CsvFileName} не найден, создаю тестовый...");
            GameServer.GenerateTestCsv(CsvFileName);
        }

        int loaded = server.LoadFromCsv(CsvFileName);
        Console.WriteLine($"Загружено игорков из {CsvFileName}: {loaded}");

        while (true)
        {
            Console.WriteLine();
            PrintMenu();
            Console.Write("Выберите дейсвие: ");
            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1": HandleConnect(server); break;
                case "2": HandleDisconnect(server); break;
                case "3": HandleShowAll(server); break;
                case "4": HandleFind(server); break;
                case "5": HandleUpdateStats(server); break;
                case "6": HandleShowInfo(server); break;
                case "7": HandleBenchmark(server); break;
                case "0":
                case null:
                    Console.WriteLine("Остановка сервреа...");
                    return;
                default:
                    Console.WriteLine("Неизвесная команда.");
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

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }

    private static int? ReadNumber(string prompt)
    {
        if (int.TryParse(ReadText(prompt), out int value))
            return value;

        Console.WriteLine("Ошибка: нужно ввести целое чилсо.");
        return null;
    }

    private static Player? AskPlayer(GameServer server)
    {
        var player = server.FindByLogin(ReadText("Введите логин: "));
        if (player == null)
            Console.WriteLine("Игрко не найден.");

        return player;
    }

    private static void HandleConnect(GameServer server)
    {
        var login = ReadText("Введите логин: ");
        bool existed = server.FindByLogin(login) != null;

        if (!server.ConnectPlayer(login))
            Console.WriteLine("Не удалось подключить: игрок уже в сети или логин некоректный.");
        else if (existed)
            Console.WriteLine("Игрок снова в сети.");
        else
            Console.WriteLine("Новый игрок подклчюен.");
    }

    private static void HandleDisconnect(GameServer server)
    {
        var player = AskPlayer(server);
        if (player == null)
            return;

        Console.WriteLine(server.DisconnectPlayer(player.Login)
            ? "Игрок отключен."
            : "Игрок уже не в сети.");
    }

    private static void HandleShowAll(GameServer server)
    {
        var players = server.GetAllPlayers();
        foreach (var player in players)
            Console.WriteLine(player);

        Console.WriteLine($"Всего игроокв: {players.Count}");
    }

    private static void HandleFind(GameServer server)
    {
        var player = AskPlayer(server);
        if (player != null)
            Console.WriteLine($"Найден: {player}");
    }

    private static void HandleUpdateStats(GameServer server)
    {
        var player = AskPlayer(server);
        if (player == null)
            return;

        var level = ReadNumber("Новый уровень: ");
        if (level == null)
            return;

        var health = ReadNumber("Новое здоровье: ");
        if (health == null)
            return;

        Console.WriteLine(server.UpdateStats(player.Login, level.Value, health.Value)
            ? "Характеристики обнолвены."
            : "Уровень должен быть не меньше 1, а здоровье не меньше 0.");
    }

    private static void HandleShowInfo(GameServer server)
    {
        var player = AskPlayer(server);
        if (player == null)
            return;

        Console.WriteLine($"Логин:    {player.Login}");
        Console.WriteLine($"Уровень:  {player.Level}");
        Console.WriteLine($"Здоровье: {player.Health}");
        Console.WriteLine($"В сети:   {(player.IsOnline ? "да" : "нет")}");
    }

    private static void HandleBenchmark(GameServer server)
    {
        var players = server.GetAllPlayers();
        if (players.Count == 0)
        {
            Console.WriteLine("Нет игроков для теста.");
            return;
        }

        var login = ReadText("Логин для поиска (Enter - последний в списке): ");
        if (login.Length == 0)
            login = players[players.Count - 1].Login;

        if (server.FindByLogin(login) == null)
        {
            Console.WriteLine("Игрко не найден.");
            return;
        }

        var (listMs, dictionaryMs) = server.BenchmarkSearch(login);
        Console.WriteLine($"10000 поисков игрока {login}:");
        Console.WriteLine($"List:       {listMs:F3} мс");
        Console.WriteLine($"Dictionary: {dictionaryMs:F3} мс");
    }
}