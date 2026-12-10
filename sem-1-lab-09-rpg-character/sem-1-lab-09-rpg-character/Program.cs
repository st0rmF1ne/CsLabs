using System.Reflection;

public class Character
{
    private readonly string _name;
    private readonly int _maxHealth;

    public string Name => _name;
    public int MaxHealth => _maxHealth;

    public string Clase { get; private set; }
    public int Lvl { get; private set; }
    public int Exp { get; private set; }
    public int Gold { get; private set; }
    public int Health { get; private set;  }
    //public int Strengh { get; private set; }
    public int Defense { get; private set; }

    public Character (string name, string clase, int maxHealth, int lvl, int exp, int gold, int health, int defense)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException("Имя не могет быть пустым");
        }
        if(string.IsNullOrEmpty(clase))
        {
            throw new ArgumentNullException("Безкалссовых не бывает");
        }
        if(maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException("хз че сказать, настолько малого хп не бывает");
        }
        if (lvl<1)
        {
            throw new ArgumentOutOfRangeException("ну тип 0 лвл эт прям плохо");
        }
        OnlyPositiveAndDobrota(exp, nameof(exp));
        OnlyPositiveAndDobrota(gold, nameof(gold));
        //OnlyPositiveAndDobrota(strengh, nameof(strengh));
        OnlyPositiveAndDobrota(defense, nameof(defense));


        _name = name;
        Clase = clase;
        _maxHealth = maxHealth;
        Lvl = lvl;
        Exp = exp;
        Gold = gold;    
        Health = health;
        //Strengh = strengh;
        Defense = defense = 0;
    }
    public Character(string name, int maxHealth)
    : this(name, "Не задан", maxHealth, 1, 0, 0, 0, 0)
    {
    }

    public static Character Load()
    {
        string[] lines = File.ReadAllLines("character.txt");
        if (lines.Length == 0)
        {
            throw new FormatException("Поч файл пустой");
        }
        string[] division = lines[0].Split("|");
        if(division.Length != 8)
        {
            throw new FormatException("Чет характеристик нехватает");
        }

        //foreach (string line in lines)
        //{
        //    if (string.IsNullOrEmpty(line)) continue;
        //    string separator = line[].Split("|");

        //}
        return new Character(division[0], division[1],
                     int.Parse(division[2]), int.Parse(division[3]),
                     int.Parse(division[4]), int.Parse(division[5]),
                     int.Parse(division[6]), int.Parse(division[7]));
    }
    public void TakeDamage(int damage)
    {
        OnlyPositiveAndDobrota(damage, nameof(damage));
        var actual = Math.Max(0, damage-Defense);
        Health = Math.Max(0, Health - actual);
    }

    public void Heal(int heal)
    {
        OnlyPositiveAndDobrota(heal, nameof(heal));
        if(Health == 0)
        {
            throw new InvalidOperationException("Персонаж мерт, press f");
        }
        Health += Math.Min(heal, MaxHealth - Health);
    }
    public void GainExperience(int amount) => Exp = Add(Exp, amount);

    public void GainGold(int amount) => Gold = Add(Gold, amount);

    public void SpendGold(int amount)
    {
        OnlyPositiveAndDobrota(amount, nameof(amount));
        if (amount > Gold)
            throw new InvalidOperationException("Недостаточно золота.");
        Gold -= amount;
    }

    public void LevelUp()
    {
        if (Lvl == int.MaxValue)
            throw new InvalidOperationException("Достигнут максимальный уровень.");
        Lvl++;
    }
    public override string ToString() =>
    $"{Name} ({Clase}), уровень {Lvl}\n" +
    $"Здоровье: {Health}/{MaxHealth}\n" +
    $"Опыт: {Exp}, золото: {Gold}\n" +
    $"защита: {Defense}\n";
    public static void OnlyPositiveAndDobrota(int value, string Nampar)
    {
        if(value<0)
        {
            throw new ArgumentOutOfRangeException(Nampar, "значение не может быть отрицательным");  
        }
    }
    private static int Add(int current, int amount)
    {
        OnlyPositiveAndDobrota(amount, nameof(amount));
        if (amount > int.MaxValue - current)
            throw new InvalidOperationException("Слишком большое значение.");
        return current + amount;
    }
}

internal class Program
{
    public static void Main()
    {
        Character player;
        try
        {
            player = Character.Load();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось загрузить персонажа: {ex.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1 - Информация  2 - Урон  3 - Лечение  4 - Опыт  5 - Получить золото");
            Console.WriteLine("6 - Потратить золото  7 - Повысить уровень  0 - Выход");

            try
            {
                switch (Console.ReadLine())
                {
                    case "1": Console.WriteLine(player); break;
                    case "2": player.TakeDamage(ReadInt("Урон:")); break;
                    case "3": player.Heal(ReadInt("Сколько здоровья:")); break;
                    case "4": player.GainExperience(ReadInt("Опыт:")); break;
                    case "5": player.GainGold(ReadInt("Золото:")); break;
                    case "6": player.SpendGold(ReadInt("Потратить:")); break;
                    case "7": player.LevelUp(); break;
                    case "0": return;
                    default: Console.WriteLine("Нет такой команды."); break;
                }
            }
            catch (ArgumentException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
            catch (InvalidOperationException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }
    }
    private static string ReadText(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine();
    }

    private static int ReadInt(string prompt)
    {
        int value;
        while (!int.TryParse(ReadText(prompt), out value))
            Console.WriteLine("Введите целое число.");
        return value;
    }
}