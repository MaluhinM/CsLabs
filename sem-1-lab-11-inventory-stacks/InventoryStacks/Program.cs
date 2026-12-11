namespace InventoryStacks;

public class ItemStack
{
    public string ItemName { get; }
    public int Count { get; }
    public int MaxSize { get; }

    public ItemStack(string itemName, int count, int maxSize)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            throw new ArgumentException("Название предмета не может быть пустым", nameof(itemName));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Количество не может быть отрицательным");

        if (maxSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSize), "Максимальный размер должен быть больше нуля");

        ItemName = itemName;
        Count = count;
        MaxSize = maxSize;
    }

    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (a.ItemName != b.ItemName)
            throw new InvalidOperationException($"Нельзя объединить разные предметы: {a.ItemName} и {b.ItemName}");
        if (a.MaxSize != b.MaxSize)
            throw new InvalidOperationException("Нельзя объединить стопки с разным максимальным размером");

        if (a.Count > int.MaxValue - b.Count)
            throw new InvalidOperationException("Переполнение: суммарное количество предметов слишком велико");

        return new ItemStack(a.ItemName, a.Count + b.Count, a.MaxSize);
    }

    public static ItemStack operator -(ItemStack a, ItemStack b)
    {
        if (a.ItemName != b.ItemName)
            throw new InvalidOperationException($"Нельзя вычесть разные предметы: {a.ItemName} и {b.ItemName}");
        if (a.Count < b.Count)
            throw new InvalidOperationException($"Недостаточно предметов {a.ItemName} для вычитания");

        return new ItemStack(a.ItemName, a.Count - b.Count, a.MaxSize);
    }

    public static bool operator ==(ItemStack? a, ItemStack? b)
    {
        if (ReferenceEquals(a, b))
            return true;
        if (a is null || b is null)
            return false;
        return a.ItemName == b.ItemName && a.Count == b.Count && a.MaxSize == b.MaxSize;
    }

    public static bool operator !=(ItemStack? a, ItemStack? b) => !(a == b);

    public override bool Equals(object? obj) => obj is ItemStack stack && this == stack;
    public override int GetHashCode() => HashCode.Combine(ItemName, Count, MaxSize);

    public List<ItemStack> SplitWithOverflow(ItemStack other)
    {
        ItemStack merged = this + other;

        List<ItemStack> result = [];
        int remaining = merged.Count;

        while (remaining > 0)
        {
            int currentSize = Math.Min(remaining, MaxSize);
            result.Add(new ItemStack(ItemName, currentSize, MaxSize));
            remaining -= currentSize;
        }
        return result;
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts < 2)
            throw new ArgumentException("Количество частей должно быть не менее двух", nameof(parts));
        if (parts > Count)
            throw new ArgumentException("Нельзя разделить стопку на части, которых больше, чем предметов", nameof(parts));

        List<ItemStack> result = [];
        int baseSize = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int currentSize = baseSize + (i == 0 ? remainder : 0);
            result.Add(new ItemStack(ItemName, currentSize, MaxSize));
        }
        return result;
    }

    public override string ToString() => $"{ItemName} x{Count} [макс: {MaxSize}]";
}

class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<ItemStack> stacks = LoadStacks("stacks.txt");

        bool working = true;
        while (working)
        {
            Console.WriteLine("""
                
                1 - Создать стопку
                2 - Объединить стопки
                3 - Вычесть стопку
                4 - Разделить стопку на части
                5 - Сравнить стопки
                6 - Показать все стопки
                0 - Выход
                """);

            int? choice = InputTools.GetNumber("Выбор: ");
            if (choice is null)
                continue;

            try
            {
                switch (choice)
                {
                    case 1:
                        HandleCreate(stacks);
                        break;
                    case 2:
                        HandleMerge(stacks);
                        break;
                    case 3:
                        HandleSubtract(stacks);
                        break;
                    case 4:
                        HandleSplit(stacks);
                        break;
                    case 5:
                        HandleCompare(stacks);
                        break;
                    case 6:
                        HandleShowAll(stacks);
                        break;
                    case 0:
                        working = false;
                        break;
                    default:
                        OutputTools.PrintError("Такой операции нет!");
                        break;
                }
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException)
            {
                OutputTools.PrintError($"Ошибка: {e.Message}");
            }
        }
    }

    private static void HandleCreate(List<ItemStack> stacks)
    {
        string name = InputTools.GetString("Название предмета: ").Trim();
        int? count = InputTools.GetNumber("Количество: ");
        int? maxSize = InputTools.GetNumber("Макс. размер: ");

        if (count is null || maxSize is null)
            return;
        if (count > maxSize)
            throw new InvalidOperationException("Количество предметов в стопке не может быть больше максимального размера стопки");

        stacks.Add(new ItemStack(name, count.Value, maxSize.Value));
        OutputTools.PrintSuccess("Стопка создана.");
    }

    private static void HandleMerge(List<ItemStack> stacks)
    {
        ItemStack? a = SelectStack(stacks);
        if (a == null)
            return;
        ItemStack? b = SelectStack(stacks);
        if (b == null)
            return;

        if (a == b)
            throw new InvalidOperationException("Нельзя объединить стопку саму с собой. Выберите две разные.");

        var result = a.SplitWithOverflow(b);
        UpdateInventory(stacks, [a, b], result);
    }

    private static void HandleSplit(List<ItemStack> stacks)
    {
        ItemStack? target = SelectStack(stacks);
        if (target == null)
            return;

        int? parts = InputTools.GetNumber("На сколько частей разделить? ");
        if (parts is null)
            return;

        var result = target.Split(parts.Value);
        UpdateInventory(stacks, [target], result);
    }

    private static void HandleSubtract(List<ItemStack> stacks)
    {
        ItemStack? a = SelectStack(stacks);
        if (a == null)
            return;
        ItemStack? b = SelectStack(stacks);
        if (b == null)
            return;

        if (a == b)
            throw new InvalidOperationException("Нельзя вычесть стопку саму из себя.");

        ItemStack result = a - b;
        UpdateInventory(stacks, [a, b], [result]);
    }

    private static void HandleCompare(List<ItemStack> stacks)
    {
        ItemStack? a = SelectStack(stacks);
        if (a == null)
            return;
        ItemStack? b = SelectStack(stacks);
        if (b == null)
            return;

        Console.WriteLine(a == b ? "Стопки полностью идентичны!" : "Стопки разные.");
    }

    private static void HandleShowAll(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }
        for (int i = 0; i < stacks.Count; i++)
            Console.WriteLine($"{i + 1}. {stacks[i]}");
    }

    private static void UpdateInventory(List<ItemStack> stacks, IEnumerable<ItemStack> toRemove, IEnumerable<ItemStack> toAdd)
    {
        foreach (var item in toRemove)
            stacks.Remove(item);

        Console.WriteLine("Результат операции:");
        foreach (var item in toAdd)
        {
            stacks.Add(item);
            Console.WriteLine($"  + {item}");
        }
    }

    private static ItemStack? SelectStack(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
            throw new InvalidOperationException("Список стопок пуст.");

        Console.WriteLine("Выберите стопку (Enter - отмена):");
        for (int i = 0; i < stacks.Count; i++)
            Console.WriteLine($"{i + 1}. {stacks[i]}");

        int? choice = InputTools.GetNumber("Номер: ");
        if (choice is null)
            return null;

        int index = choice.Value - 1;
        if (index < 0 || index >= stacks.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Неверный номер стопки");

        return stacks[index];
    }

    private static List<ItemStack> LoadStacks(string path)
    {
        if (!File.Exists(path))
            return [];
        List<ItemStack> result = [];
        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');
            if (parts.Length == 2 && int.TryParse(parts[1], out int count))
                result.Add(new ItemStack(parts[0], count, 999));
        }
        return result;
    }
}
