using Fastenshtein;
using System.Collections.ObjectModel;

namespace GameServer;

public class Room(string name)
{
    public string Name { get; } = name;
    private readonly List<Player> _players = [];
    public IReadOnlyList<Player> Players => _players;

    internal void AddPlayer(Player player)
    {
        _players.Add(player);
    }

    internal void RemovePlayer(Player player)
    {
        _players.Remove(player);
    }
}

public class Player
{
    private readonly string _login;
    private int _level;
    private int _health;
    private bool _isOnline;

    public string Login => _login;
    public int Level => _level;
    public int Health => _health;
    public bool IsOnline => _isOnline;

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым", nameof(login));
        if (level < 0)
            throw new ArgumentOutOfRangeException(nameof(level), level, "Уровень не может быть отрицательным");
        if (health < 0)
            throw new ArgumentOutOfRangeException(nameof(health), health, "Здоровье не может быть отрицательным");

        _login = login;
        _level = level;
        _health = health;
        _isOnline = isOnline;
    }

    public void SetLevel(int level)
    {
        if (level < 0)
            throw new ArgumentOutOfRangeException("Уровень не может быть отрицательным");
        _level = level;
    }

    public void SetHealth(int health)
    {
        if (health < 0)
            throw new ArgumentOutOfRangeException("Здоровье не может быть отрицательным");
        _health = health;
    }

    public void SetOnlineStatus(bool status)
    {
        _isOnline = status;
    }

    public void IncreaseLevel(int points)
    {
        if (points < 0)
            throw new ArgumentOutOfRangeException("Очки уровня не могут быть отрицательными");
        _level += points;
    }

    public void DecreaseLevel(int points)
    {
        if (points < 0)
            throw new ArgumentOutOfRangeException("Очки уровня не могут быть отрицательными");
        if (points > _level)
            throw new InvalidOperationException("Уровень не может быть отрицательным");
        _level -= points;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException("Количество урона не может быть отрицательным");
        if (damage > _health)
            _health = 0;
        else
            _health -= damage;
    }

    public void Heal(int health)
    {
        if (health < 0)
            throw new ArgumentOutOfRangeException("Количество здоровья не может быть отрицательным");
        _health += health;
    }

    public void Connect()
    {
        if (_isOnline)
            throw new InvalidOperationException("Игрок уже подключён");
        _isOnline = true;
    }

    public void Disconnect()
    {
        if (!_isOnline)
            throw new InvalidOperationException("Игрок уже отключён");
        _isOnline = false;
    }

    public void SwitchOnlineStatus()
    {
        if (_isOnline)
            Disconnect();
        else
            Connect();
    }
}

public static class PlayerFileLoader
{
    public static IEnumerable<Player> Load(string filename)
    {
        string[] lines = File.ReadAllLines(filename);
        HashSet<string> seen = [];
        for (int i = 0; i < lines.Length; i++)
        {
            Player player = ParseLine(lines[i], i + 1);
            if (!seen.Add(player.Login))
                throw new InvalidDataException($"Строка {i + 1}: Дубликат логина '{player.Login}'");
            yield return player;
        }
    }

    public static Player ParseLine(string line, int lineNumber = 0)
    {
        string[] elements = line.Split('|');
        if (elements.Length != 4
            || !int.TryParse(elements[1], out int level)
            || !int.TryParse(elements[2], out int health)
            || !bool.TryParse(elements[3], out bool isOnline))
        {
            string where = lineNumber > 0 ? $"Строка {lineNumber}: " : "";
            throw new InvalidDataException($"{where}Неверный формат");
        }
        return new Player(elements[0], level, health, isOnline);
    }
}

public class GameServer
{
    private readonly List<Player> _playersList;
    private readonly Dictionary<string, Player> _playersDict;
    private readonly List<Room> _rooms;

    private readonly ReadOnlyCollection<Player> _playersListView;
    private readonly ReadOnlyDictionary<string, Player> _playersDictView;
    private readonly ReadOnlyCollection<Room> _roomsView;

    public IReadOnlyList<Player> PlayersList => _playersListView;
    public IReadOnlyDictionary<string, Player> PlayersDict => _playersDictView;
    public IReadOnlyList<Room> Rooms => _roomsView;

    public GameServer(IEnumerable<Player>? players = null, IEnumerable<Room>? rooms = null)
    {
        _playersList = players?.ToList() ?? [];
        _playersDict = _playersList.ToDictionary(x => x.Login);
        _rooms = rooms?.ToList() ?? [];

        _playersListView = _playersList.AsReadOnly();
        _playersDictView = _playersDict.AsReadOnly();
        _roomsView = _rooms.AsReadOnly();
    }

    public static GameServer Load(string filename)
    {
        return new(PlayerFileLoader.Load(filename));
    }

    private static string GetOnlineStatus(Player player)
    {
        return player.IsOnline ? "Online" : "Offline";
    }

    public void AddPlayer(Player player)
    {
        if (IsPlayerExists(player.Login))
        {
            throw new InvalidOperationException("Игрок с таким логином уже существует");
        }
        else
        {
            _playersList.Add(player);
            _playersDict[player.Login] = player;
        }
    }

    public void RemovePlayer(string login)
    {
        if (_playersDict.Remove(login, out Player? player))
        {
            _playersList.Remove(player);
            foreach (Room room in _rooms)
                room.RemovePlayer(player);
        }
        else
        {
            throw new InvalidOperationException("Игрока с таким логином не существует");
        }
    }

    public void ConnectPlayer(string login)
    {
        Player? player = GetPlayerByLogin(login) ?? throw new InvalidOperationException("Игрока с таким логином не существует");
        player.Connect();
    }

    public void DisconnectPlayer(string login)
    {
        Player? player = GetPlayerByLogin(login) ?? throw new InvalidOperationException("Игрока с таким логином не существует");
        player.Disconnect();
    }

    public string GetPlayersList()
    {
        if (_playersList.Count == 0)
        {
            return "Нет игроков на сервере";
        }
        string result = "Игроки на сервере:";

        for (int i = 0; i < _playersList.Count; i++)
        {
            result += $"\n{i + 1}. {_playersList[i].Login} • {_playersList[i].Level} lvl • {_playersList[i].Health} HP [{GetOnlineStatus(_playersList[i])}]";
        }

        return result;
    }

    public bool IsPlayerExists(string login)
    {
        return !string.IsNullOrWhiteSpace(login) && _playersDict.ContainsKey(login);
    }

    public Player? GetPlayerByLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login) || !_playersDict.TryGetValue(login, out Player? player))
        {
            return null;
        }
        return player;
    }

    public string? CorrectLogin(string login, int maxDistance = 3)
    {
        int distance = maxDistance + 1;
        string? result = null;
        foreach (string playerLogin in _playersDict.Keys)
        {
            int currentDistance = Levenshtein.Distance(login, playerLogin);
            if (currentDistance < distance)
            {
                distance = currentDistance;
                result = playerLogin;
            }
        }
        return result;
    }

    public Player? FindByLogin(string login)
    {
        string? correctedLogin = CorrectLogin(login);
        if (correctedLogin is null)
            return null;
        return GetPlayerByLogin(correctedLogin);
    }

    public void EditPlayer(string login, int? level, int? health, bool? isOnline)
    {
        Player? player = GetPlayerByLogin(login) ?? throw new InvalidOperationException("Игрока с таким логином не существует");

        if (level.HasValue && level.Value < 0)
            throw new ArgumentOutOfRangeException(nameof(level), level, "Уровень не может быть отрицательным");
        if (health.HasValue && health.Value < 0)
            throw new ArgumentOutOfRangeException(nameof(health), health, "Здоровье не может быть отрицательным");

        if (level.HasValue)
            player.SetLevel(level.Value);
        if (health.HasValue)
            player.SetHealth(health.Value);
        if (isOnline.HasValue)
            player.SetOnlineStatus(isOnline.Value);
    }

    public string GetPlayerInfoString(Player player)
    {
        string[] keys =
        [
            "Login:", "Level:", "Health:", "Status:"
        ];
        string[] values =
        [
            player.Login, player.Level.ToString(), player.Health.ToString(), GetOnlineStatus(player)
        ];
        int maxKeyLength = keys.Max(s => s.Length);
        int maxValueLength = values.Max(s => s.Length);

        List<string> enteredRoomNames = [];
        foreach (Room room in _rooms)
        {
            if (room.Players.Contains(player))
                enteredRoomNames.Add(room.Name);
        }
        int maxListWidth = enteredRoomNames.Count == 0 ? 0 : enteredRoomNames.Max(s => s.Length) + enteredRoomNames.Count.ToString().Length + 2;

        int sumWidth = maxKeyLength + maxValueLength + 1;
        int minWidth = Math.Max(maxListWidth, 16);
        int totalWidth = Math.Max(sumWidth, minWidth) + 2;
        if (sumWidth < minWidth)
        {
            maxValueLength = minWidth - maxKeyLength - 1;
            sumWidth = minWidth;
        }
        string horizontalLine = new('─', totalWidth);
        string masterFormat = "│ {0} │\n";
        string format1 = string.Format(masterFormat, "{0,-" + maxKeyLength + "} {1,-" + maxValueLength + "}");
        string format2 = string.Format(masterFormat, "{0,-" + sumWidth + "}");
        string subsectionTitle = enteredRoomNames.Count == 0 ? "No entered rooms" : "Entered Rooms";
        string subsectionLeftPadding = new(' ', (totalWidth - subsectionTitle.Length - 1) / 2);
        string subsectionRightPadding = (totalWidth - subsectionTitle.Length - 1) % 2 == 0 ? new(' ', (totalWidth - subsectionTitle.Length - 1) / 2 - 1) : subsectionLeftPadding;

        string result = $"╭{horizontalLine}╮\n";

        for (int i = 0; i < keys.Length; i++)
        {
            result += string.Format(format1, keys[i], values[i]);
        }

        result += $"├{horizontalLine}┤\n";
        result += string.Format(masterFormat, $"{subsectionLeftPadding}{subsectionTitle}{subsectionRightPadding}");

        int counter = 1;
        foreach (string room in enteredRoomNames)
        {
            result += string.Format(format2, $"{counter}. {room}");
            counter++;
        }

        result += $"╰{horizontalLine}╯";

        return result;
    }

    public bool IsRoomExists(string name)
    {
        foreach (Room room in _rooms)
            if (room.Name == name)
                return true;
        return false;
    }

    public Room? GetRoomByName(string name)
    {
        foreach (Room room in _rooms)
            if (room.Name == name)
                return room;
        return null;
    }

    public bool CreateRoom(string name)
    {
        if (IsRoomExists(name))
            return false;
        _rooms.Add(new Room(name));
        return true;
    }

    public bool RemoveRoom(string name)
    {
        Room? room = GetRoomByName(name);
        if (room is null)
            return false;
        _rooms.Remove(room);
        return true;
    }

    public void AddPlayerToRoom(string login, string roomName)
    {
        Player player = GetPlayerByLogin(login)
        ?? throw new InvalidOperationException("Игрока с таким логином не существует");
        Room room = GetRoomByName(roomName)
        ?? throw new InvalidOperationException("Такой комнаты не существует");
        if (room.Players.Contains(player))
            throw new InvalidOperationException("Игрок уже в комнате");
        room.AddPlayer(player);
    }

    public void RemovePlayerFromRoom(string login, string roomName)
    {
        Player player = GetPlayerByLogin(login)
        ?? throw new InvalidOperationException("Игрока с таким логином не существует");
        Room room = GetRoomByName(roomName)
        ?? throw new InvalidOperationException("Такой комнаты не существует");
        if (!room.Players.Contains(player))
            throw new InvalidOperationException("Игрок не состоит в этой комнате");
        room.RemovePlayer(player);
    }
}

class Program
{
    private static GameServer _server = null!;

    public static void ShowMenu()
    {
        Console.WriteLine("""

            1  - Подключить/добавить игрока
            2  - Отключить игрока
            3  - Удалить игрока
            4  - Показать всех игроков
            5  - Найти игрока
            6  - Изменить характеристики игрока
            7  - Показать информацию об игроке
            8  - Добавить игрока в комнату
            9  - Удалить игрока из комнаты
            10 - Создать комнату
            11 - Удалить комнату
            12 - Показать все комнаты
            13 - Показать участников комнаты
            0  - Выход
            """);
    }

    public static void HandleConnectOrAdd()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        if (_server.IsPlayerExists(login))
        {
            _server.ConnectPlayer(login);
            OutputTools.PrintSuccess($"Игрок '{login}' успешно подключён");
            return;
        }

        int? level = InputTools.GetNumber("Уровень: ");
        if (level is null)
            return;
        int? health = InputTools.GetNumber("Здоровье: ");
        if (health is null)
            return;

        _server.AddPlayer(new Player(login, level.Value, health.Value, true));
        OutputTools.PrintSuccess($"Игрок '{login}' успешно добавлен");
    }

    public static void HandleDisconnect()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        Player? player = _server.GetPlayerByLogin(login);
        if (player is null)
        {
            string? suggestion = _server.CorrectLogin(login);
            OutputTools.PrintError(
                suggestion is not null
                ? $"Игрока '{login}' не существует. Возможно, вы имели в виду '{suggestion}'. Введите точный логин."
                : "Игрока с таким логином не существует"
                );
            return;
        }

        _server.DisconnectPlayer(player.Login);
        OutputTools.PrintSuccess($"Игрок '{player.Login}' успешно отключён");
    }

    public static void HandleRemove()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        _server.RemovePlayer(login);
        OutputTools.PrintSuccess($"Игрок '{login}' успешно удалён");
    }

    public static void HandleShowAll()
    {
        Console.WriteLine(_server.GetPlayersList());
    }

    public static void HandleFind()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        Player? exact = _server.GetPlayerByLogin(login);
        if (exact is not null)
        {
            OutputTools.PrintSuccess($"Игрок найден: {exact.Login}");
            return;
        }

        string? suggestion = _server.CorrectLogin(login);
        if (suggestion is null)
            OutputTools.PrintError("Не удалось найти игрока с таким логином");
        else
            OutputTools.PrintWarning($"Точного совпадения нет. Возможно, вы имели в виду: {suggestion}");
    }

    public static void HandleEdit()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        Player? exact = _server.GetPlayerByLogin(login);
        if (exact is not null)
        {
            int? level = InputTools.GetNumber("Уровень (Enter - не менять): ");
            int? health = InputTools.GetNumber("Здоровье (Enter - не менять): ");
            string statusInput = InputTools.GetString("Статус (Enter - не менять): ");
            bool? isOnline;
            if (bool.TryParse(statusInput, out bool isOnlineValue))
                isOnline = isOnlineValue;
            else
                isOnline = null;
            _server.EditPlayer(login, level, health, isOnline);
            OutputTools.PrintSuccess($"Характеристики игрока {login} успешно изменены");
            return;
        }

        string? suggestion = _server.CorrectLogin(login);
        if (suggestion is null)
            OutputTools.PrintError("Не удалось найти игрока с таким логином");
        else
            OutputTools.PrintWarning($"Точного совпадения нет. Возможно, вы имели в виду: {suggestion}");
    }

    public static void HandleView()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        Player? player = _server.FindByLogin(login);
        if (player is null)
        {
            OutputTools.PrintError("Не удалось найти игрока с таким логином");
            return;
        }

        OutputTools.PrintSuccess($"Характеристики игрока {player.Login}:");
        OutputTools.PrintSuccess(_server.GetPlayerInfoString(player));
    }

    public static void HandleAddToRoom()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        Player? exact = _server.GetPlayerByLogin(login);
        if (exact is null)
        {
            string? suggestion = _server.CorrectLogin(login);
            OutputTools.PrintError(suggestion is not null
                ? $"Игрока '{login}' не существует. Возможно, вы имели в виду '{suggestion}'"
                : "Игрока с таким логином не существует");
            return;
        }

        string roomName = InputTools.GetString("Название комнаты для добавления: ").Trim();
        if (string.IsNullOrWhiteSpace(roomName))
            return;

        _server.AddPlayerToRoom(login, roomName);
        OutputTools.PrintSuccess($"Игрок {login} добавлен в комнату {roomName}");
    }

    public static void HandleRemoveFromRoom()
    {
        string login = InputTools.GetString("Логин: ").Trim();
        if (string.IsNullOrWhiteSpace(login))
            return;

        Player? exact = _server.GetPlayerByLogin(login);
        if (exact is null)
        {
            string? suggestion = _server.CorrectLogin(login);
            OutputTools.PrintError(suggestion is not null
                ? $"Игрока '{login}' не существует. Возможно, вы имели в виду '{suggestion}'"
                : "Игрока с таким логином не существует");
            return;
        }

        string roomName = InputTools.GetString("Название комнаты для удаления: ").Trim();
        if (string.IsNullOrWhiteSpace(roomName))
            return;

        _server.RemovePlayerFromRoom(login, roomName);
        OutputTools.PrintSuccess($"Игрок {login} удалён из комнаты {roomName}");
    }

    public static void HandleCreateRoom()
    {
        string roomName = InputTools.GetString("Название комнаты: ").Trim();
        if (string.IsNullOrWhiteSpace(roomName))
            return;

        if (_server.CreateRoom(roomName))
            OutputTools.PrintSuccess($"Комната {roomName} успешно создана");
        else
            OutputTools.PrintError("Такая комната уже существует");
    }

    public static void HandleRemoveRoom()
    {
        string roomName = InputTools.GetString("Название комнаты: ").Trim();
        if (string.IsNullOrWhiteSpace(roomName))
            return;

        if (_server.RemoveRoom(roomName))
            OutputTools.PrintSuccess($"Комната {roomName} успешно удалена");
        else
            OutputTools.PrintError("Такой комнаты не существует");
    }

    public static void HandleViewAllRooms()
    {
        if (_server.Rooms.Count == 0)
        {
            OutputTools.PrintError("Никакие комнаты ещё не были созданы");
            return;
        }

        Console.WriteLine("Все существующие комнаты:");
        for (int i = 0; i < _server.Rooms.Count; i++)
            Console.WriteLine($"{i + 1}. {_server.Rooms[i].Name} ({_server.Rooms[i].Players.Count})");
    }

    public static void HandleViewRoom()
    {
        string roomName = InputTools.GetString("Название комнаты: ").Trim();
        if (string.IsNullOrWhiteSpace(roomName))
            return;
        Room? room = _server.GetRoomByName(roomName);
        if (room is null)
        {
            OutputTools.PrintError("Такой комнаты не существует");
            return;
        }
        if (room.Players.Count == 0)
        {
            OutputTools.PrintError("В комнате пока нет участников");
            return;
        }

        Console.WriteLine("Участники комнаты:");
        for (int i = 0; i < room.Players.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {room.Players[i].Login}");
        }
    }

    public static void Main()
    {
        _server = GameServer.Load("players.csv");
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool working = true;
        while (working)
        {
            ShowMenu();
            int? option = InputTools.GetNumber("Выбор: ");
            try
            {
                switch (option)
                {
                    case 1:
                        HandleConnectOrAdd();
                        break;
                    case 2:
                        HandleDisconnect();
                        break;
                    case 3:
                        HandleRemove();
                        break;
                    case 4:
                        HandleShowAll();
                        break;
                    case 5:
                        HandleFind();
                        break;
                    case 6:
                        HandleEdit();
                        break;
                    case 7:
                        HandleView();
                        break;
                    case 8:
                        HandleAddToRoom();
                        break;
                    case 9:
                        HandleRemoveFromRoom();
                        break;
                    case 10:
                        HandleCreateRoom();
                        break;
                    case 11:
                        HandleRemoveRoom();
                        break;
                    case 12:
                        HandleViewAllRooms();
                        break;
                    case 13:
                        HandleViewRoom();
                        break;
                    case 0:
                        Console.WriteLine("Пока!");
                        working = false;
                        break;
                    case null:
                        break;
                    default:
                        OutputTools.PrintError("Такой операции нет! Попробуйте ещё раз");
                        break;
                }
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException)
            {
                OutputTools.PrintError(e.Message);
            }
        }
    }
}
