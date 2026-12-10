namespace GameWorld;

public class Player(int initialHealth)
{
    public const int MaxHealth = 30;
    public int Health { get; private set; } = Math.Clamp(initialHealth, 0, MaxHealth);

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentException("Урон не может быть отрицательным.");
        Health = Math.Max(0, Health - damage);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Лечение не может быть отрицательным.");
        Health = Math.Min(MaxHealth, Health + amount);
    }
}

public abstract class GameObject(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public abstract char MapSymbol { get; }

    public abstract string Interact(Player player);
}

public class Monster(int x, int y) : GameObject(x, y)
{
    public override char MapSymbol => 'M';
    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return $"Монстр атакует! Вы получили 10 урона. Здоровье: {player.Health}";
    }
}

public class Campfire(int x, int y) : GameObject(x, y)
{
    public override char MapSymbol => 'F';
    public override string Interact(Player player)
    {
        player.Heal(5);
        return $"Костёр согревает. Вы наполняетесь решимостью, восстанавливая здоровье. Здоровье: {player.Health}";
    }
}

public class Chest(int x, int y) : GameObject(x, y)
{
    private bool _isOpen;

    public override char MapSymbol => _isOpen ? 'c' : 'C';

    public override string Interact(Player player)
    {
        if (_isOpen)
            return "Сундук уже открыт.";

        _isOpen = true;
        return "Сундук открыт!";
    }
}

public class Trap(int x, int y) : GameObject(x, y)
{
    private bool _isTriggered;

    public override char MapSymbol => _isTriggered ? 't' : 'T';

    public override string Interact(Player player)
    {
        if (_isTriggered)
            return "Ловушка уже сработала.";

        _isTriggered = true;
        player.TakeDamage(15);
        return $"Ловушка сработала! Вы получили 15 урона. Здоровье: {player.Health}";
    }
}