namespace InventoryStacks;

public class EmptyUserInput : Exception
{
    public EmptyUserInput() : base("Пользователь ничего не ввёл")
    {
    }

    public EmptyUserInput(string message) : base(message)
    {
    }

    public EmptyUserInput(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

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
            throw new ArgumentOutOfRangeException(nameof(count), "Количество предметов не может быть отрицательным");
        if (maxSize < 0)
            throw new ArgumentOutOfRangeException(nameof(maxSize), "Максимальный размер стопки не может быть отрицательным");

        ItemName = itemName;
        Count = count;
        MaxSize = maxSize;
    }

    public ItemStack MergeWith(ItemStack stack)
    {
        if (ItemName != stack.ItemName)
            throw new InvalidOperationException($"Нельзя объединить разные предметы: {ItemName} и {stack.ItemName}");

        return new(ItemName, Count + stack.Count, MaxSize);
    }

    public ItemStack Subtract(ItemStack stack)
    {
        if (ItemName != stack.ItemName)
            throw new InvalidOperationException($"Нельзя вычесть разные предметы: {ItemName} и {stack.ItemName}");

        int newCount = Count - stack.Count;
        if (newCount < 0)
            throw new InvalidOperationException($"Недостаточно предметов {ItemName}. В наличии: {Count}, нужно вычесть: {stack.Count}");

        return new(ItemName, newCount, MaxSize);
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0)
            throw new ArgumentException("Количество частей должно быть положительным.", nameof(parts));

        List<ItemStack> result = [];
        int baseSize = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int currentSize = baseSize + (i == 0 ? remainder : 0);
            if (currentSize > 0)
                result.Add(new ItemStack(ItemName, currentSize, MaxSize));
        }

        return result;
    }

    public bool IsEqual(ItemStack? stack)
    {
        if (stack is null)
            return false;
        return ItemName == stack.ItemName && Count == stack.Count && MaxSize == stack.MaxSize;
    }

    public bool IsNotEqual(ItemStack? stack)
    {
        return !IsEqual(stack);
    }

    public override string ToString() => $"{ItemName} x{Count}";

    public List<ItemStack> SplitWithOverflow(ItemStack stack)
    {
        if (ItemName != stack.ItemName)
            throw new InvalidOperationException("Нельзя объединить разные предметы.");

        int totalCount = Count + stack.Count;
        List<ItemStack> result = [];

        while (totalCount > 0)
        {
            int currentSize = Math.Min(totalCount, MaxSize);
            result.Add(new ItemStack(ItemName, currentSize, MaxSize));
            totalCount -= currentSize;
        }

        return result;
    }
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
                4 - Разбить стопку на части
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
                        {
                            string name = InputTools.GetString("Название предмета: ").Trim();
                            int count = InputTools.GetNumber("Количество: ") ?? 0;
                            int maxSize = InputTools.GetNumber("Максимальный размер стопки: ") ?? 999;
                            stacks.Add(new ItemStack(name, count, maxSize));
                            break;
                        }

                    case 2:
                        {
                            ItemStack a = SelectStack(stacks);
                            ItemStack b = SelectStack(stacks);
                            var overflowResult = a.SplitWithOverflow(b);

                            stacks.Remove(a);
                            stacks.Remove(b);
                            Console.WriteLine($"Получилось {overflowResult.Count} стопок:");
                            foreach (var s in overflowResult)
                            {
                                stacks.Add(s);
                                Console.WriteLine(s);
                            }
                            break;
                        }

                    case 3:
                        {
                            ItemStack a = SelectStack(stacks);
                            ItemStack b = SelectStack(stacks);
                            ItemStack diff = a.Subtract(b);

                            stacks.Remove(a);
                            stacks.Remove(b);
                            stacks.Add(diff);
                            Console.WriteLine($"Результат: {diff}");
                            break;
                        }

                    case 4:
                        {
                            ItemStack stack = SelectStack(stacks);
                            int? parts = InputTools.GetNumber("Количество стопок: ");
                            if (parts is null)
                                break;
                            var overflowResult = stack.Split(parts.Value);

                            stacks.Remove(stack);
                            Console.WriteLine($"Получилось {parts} стопок:");
                            foreach (var s in overflowResult)
                            {
                                stacks.Add(s);
                                Console.WriteLine(s);
                            }
                            break;
                        }

                    case 5:
                        {
                            ItemStack a = SelectStack(stacks);
                            ItemStack b = SelectStack(stacks);
                            Console.WriteLine(a.IsEqual(b) ? "Стопки равны!" : "Стопки разные!");
                            break;
                        }

                    case 6:
                        {
                            Console.WriteLine("Текущие стопки:");
                            for (int i = 0; i < stacks.Count; i++)
                                Console.WriteLine($"{i + 1}. {stacks[i]}");
                            break;
                        }

                    case 0:
                        Console.WriteLine("Пока!");
                        working = false;
                        break;

                    default:
                        OutputTools.PrintError("Такой операции нет! Попробуйте ещё раз");
                        break;
                }
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException or FormatException)
            {
                OutputTools.PrintError($"Ошибка: {e.Message}");
            }

            catch (EmptyUserInput)
            {
            }
        }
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

    private static ItemStack SelectStack(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
            throw new InvalidOperationException("Список стопок пуст");

        Console.WriteLine("Выберите стопку:");
        for (int i = 0; i < stacks.Count; i++)
            Console.WriteLine($"{i + 1}. {stacks[i]}");

        int? choice = InputTools.GetNumber("Номер: ");
        if (choice is null)
            throw new EmptyUserInput();

        int index = choice.Value - 1;

        if (index < 0 || index >= stacks.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Неверный номер стопки");

        return stacks[index];
    }
}
