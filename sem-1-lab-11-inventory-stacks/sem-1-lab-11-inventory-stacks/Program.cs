using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System;
using System.Collections.Generic;

public sealed class ItemStack : IEquatable<ItemStack>
{
    public const int DefaultMaxStackSize = 999;

    private static readonly Dictionary<string, int> MaxStackSizes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Камень"] = 999,
        ["Факел"] = 99,
        ["Деревянный блок"] = 999,
        ["Железный слиток"] = 999
    };

    public string Item { get; }
    public int Count { get; }
    public int MaxCount { get; }

    public ItemStack(string item, int count, int? maxCount = null)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException("Название предмета не может быть пустым.", nameof(item));

        string normalizedItem = item.Trim();
        int resolvedMax = maxCount ?? GetMaxStackSize(normalizedItem);

        if (resolvedMax <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCount), "Максимальный размер стопки должен быть больше 0.");

        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Количество предметов в стопке должно быть больше 0.");

        if (count > resolvedMax)
            throw new ArgumentOutOfRangeException(
                nameof(count),
                $"Количество ({count}) превышает максимальный размер стопки для '{normalizedItem}' ({resolvedMax}).");

        Item = normalizedItem;
        Count = count;
        MaxCount = resolvedMax;
    }

    public static int GetMaxStackSize(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            return DefaultMaxStackSize;

        return MaxStackSizes.TryGetValue(item.Trim(), out int max) ? max : DefaultMaxStackSize;
    }

    public static bool AreSameItem(ItemStack? left, ItemStack? right)
    {
        if (left is null || right is null)
            return false;

        return string.Equals(left.Item, right.Item, StringComparison.OrdinalIgnoreCase);
    }

    private static void EnsureSameItem(ItemStack left, ItemStack right, string operationName)
    {
        if (!AreSameItem(left, right))
            throw new InvalidOperationException(
                $"Невозможно выполнить '{operationName}' для разных предметов: '{left.Item}' и '{right.Item}'.");
    }

    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        EnsureSameItem(left, right, "сложение");

        long total = (long)left.Count + right.Count;
        if (total > left.MaxCount)
            throw new InvalidOperationException(
                $"Переполнение стопки '{left.Item}': {total} > {left.MaxCount}. Используйте MergeWithOverflow.");

        return new ItemStack(left.Item, (int)total, left.MaxCount);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        ArgumentNullException.ThrowIfNull(stack);

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Уменьшаемое количество должно быть больше 0.");

        if (amount >= stack.Count)
            throw new InvalidOperationException(
                $"Нельзя вычесть {amount} из стопки '{stack.Item}' размером {stack.Count} (останется 0 или меньше).");

        return new ItemStack(stack.Item, stack.Count - amount, stack.MaxCount);
    }

    public static ItemStack operator -(ItemStack left, ItemStack right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        EnsureSameItem(left, right, "вычитание");

        return left - right.Count;
    }

    public static List<ItemStack> MergeWithOverflow(ItemStack left, ItemStack right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        EnsureSameItem(left, right, "объединение с переполнением");

        long remaining = (long)left.Count + right.Count;
        int max = left.MaxCount;
        var result = new List<ItemStack>();

        while (remaining > 0)
        {
            int chunk = (int)Math.Min(remaining, max);
            result.Add(new ItemStack(left.Item, chunk, max));
            remaining -= chunk;
        }

        return result;
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 1)
            throw new ArgumentOutOfRangeException(nameof(parts), "Количество частей должно быть больше 1.");

        if (parts > Count)
            throw new InvalidOperationException(
                $"Нельзя разделить стопку '{Item}' ({Count} шт.) на {parts} частей: в некоторых частях будет 0 предметов.");

        int baseCount = Count / parts;
        int remainder = Count % parts;

        var result = new List<ItemStack>(parts);
        for (int i = 0; i < parts; i++)
        {
            int currentCount = baseCount + (i == 0 ? remainder : 0);
            result.Add(new ItemStack(Item, currentCount, MaxCount));
        }

        return result;
    }

    public List<ItemStack> SplitWithOverflow(int parts)
    {
        List<ItemStack> initialParts = Split(parts);
        var finalStacks = new List<ItemStack>();

        foreach (ItemStack part in initialParts)
        {
            long remaining = part.Count;
            while (remaining > 0)
            {
                int chunk = (int)Math.Min(remaining, part.MaxCount);
                finalStacks.Add(new ItemStack(part.Item, chunk, part.MaxCount));
                remaining -= chunk;
            }
        }

        return finalStacks;
    }

    public bool Equals(ItemStack? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Count == other.Count &&
               string.Equals(Item, other.Item, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => Equals(obj as ItemStack);

    public override int GetHashCode() =>
        HashCode.Combine(Item.ToLowerInvariant(), Count);

    public static bool operator ==(ItemStack? left, ItemStack? right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(ItemStack? left, ItemStack? right) => !(left == right);

    public override string ToString() => $"{Item} x{Count}";
}

public static class StackStorageLoader
{
    public static List<ItemStack> LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл со стартовыми стопками не найден: {filePath}", filePath);

        var stacks = new List<ItemStack>();
        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                continue;

            string[] parts = line.Split('|');
            if (parts.Length != 2)
                throw new FormatException($"Некорректный формат строки {i + 1} в '{filePath}': '{line}'. Ожидается 'item|count'.");

            string itemName = parts[0].Trim();
            if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
                throw new FormatException($"Некорректное число в строке {i + 1} в '{filePath}': '{parts[1]}'.");

            stacks.Add(new ItemStack(itemName, count));
        }

        return stacks;
    }
}

internal static class Program
{
    private const string DefaultFilePath = "stacks.txt";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<ItemStack> inventory;
        try
        {
            inventory = StackStorageLoader.LoadFromFile(DefaultFilePath);
            Console.WriteLine($"Загружено стопок из {DefaultFilePath}: {inventory.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Предупреждение при загрузке {DefaultFilePath}: {ex.Message}");
            Console.WriteLine("Используется набор стопок по умолчанию.");
            inventory = new List<ItemStack>
            {
                new("Камень", 25),
                new("Факел", 40),
                new("Деревянный блок", 120),
                new("Железный слиток", 8)
            };
        }

        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateStack(inventory);
                        break;
                    case "2":
                        MergeStacks(inventory);
                        break;
                    case "3":
                        SplitStack(inventory);
                        break;
                    case "4":
                        CompareStacks(inventory);
                        break;
                    case "5":
                        ShowAllStacks(inventory);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда. Выберите пункт меню от 0 до 5.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - Создать стопку");
        Console.WriteLine("2 - Объединить стопки");
        Console.WriteLine("3 - Разделить стопку");
        Console.WriteLine("4 - Сравнить стопки");
        Console.WriteLine("5 - Показать все стопки");
        Console.WriteLine("0 - Выход");
        Console.Write("Выберите действие: ");
    }

    private static void ShowAllStacks(List<ItemStack> inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine("--- Текущие стопки ---");
        for (int i = 0; i < inventory.Count; i++)
        {
            Console.WriteLine($"{i}: {inventory[i]} (макс. {inventory[i].MaxCount})");
        }
    }

    private static void CreateStack(List<ItemStack> inventory)
    {
        Console.Write("Название предмета: ");
        string item = Console.ReadLine() ?? string.Empty;

        Console.Write("Количество: ");
        int count = ReadInt();

        var created = new ItemStack(item, count);
        inventory.Add(created);
        Console.WriteLine($"Создана стопка: {created}");
    }

    private static void MergeStacks(List<ItemStack> inventory)
    {
        ShowAllStacks(inventory);
        if (inventory.Count < 2)
        {
            Console.WriteLine("Для объединения нужно минимум две стопки.");
            return;
        }

        Console.Write("Индекс первой стопки: ");
        int firstIndex = ReadIndex(inventory.Count);

        Console.Write("Индекс второй стопки: ");
        int secondIndex = ReadIndex(inventory.Count);

        if (firstIndex == secondIndex)
            throw new InvalidOperationException("Нельзя объединить стопку саму с собой по одному индексу.");

        ItemStack first = inventory[firstIndex];
        ItemStack second = inventory[secondIndex];

        List<ItemStack> merged = ItemStack.MergeWithOverflow(first, second);

        foreach (int idx in new[] { firstIndex, secondIndex }.OrderByDescending(i => i))
        {
            inventory.RemoveAt(idx);
        }

        inventory.AddRange(merged);
        Console.WriteLine("Результат объединения:");
        foreach (ItemStack stack in merged)
        {
            Console.WriteLine($"  {stack}");
        }
    }

    private static void SplitStack(List<ItemStack> inventory)
    {
        ShowAllStacks(inventory);
        if (inventory.Count == 0)
            return;

        Console.Write("Индекс стопки для разделения: ");
        int index = ReadIndex(inventory.Count);

        Console.Write("На сколько частей разделить: ");
        int parts = ReadInt();

        ItemStack target = inventory[index];
        List<ItemStack> splitResult = target.SplitWithOverflow(parts);

        inventory.RemoveAt(index);
        inventory.AddRange(splitResult);

        Console.WriteLine("Результат разделения:");
        foreach (ItemStack stack in splitResult)
        {
            Console.WriteLine($"  {stack}");
        }
    }

    private static void CompareStacks(List<ItemStack> inventory)
    {
        ShowAllStacks(inventory);
        if (inventory.Count < 2)
        {
            Console.WriteLine("Для сравнения нужно минимум две стопки.");
            return;
        }

        Console.Write("Индекс первой стопки: ");
        int firstIndex = ReadIndex(inventory.Count);

        Console.Write("Индекс второй стопки: ");
        int secondIndex = ReadIndex(inventory.Count);

        ItemStack first = inventory[firstIndex];
        ItemStack second = inventory[secondIndex];

        Console.WriteLine($"{first} == {second} -> {first == second}");
        Console.WriteLine($"{first} != {second} -> {first != second}");
    }

    private static int ReadInt()
    {
        string? input = Console.ReadLine();
        if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            throw new FormatException($"Некорректное целое число: '{input}'.");

        return value;
    }

    private static int ReadIndex(int count)
    {
        int index = ReadInt();
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index), $"Индекс {index} вне диапазона [0..{count - 1}].");

        return index;
    }
}