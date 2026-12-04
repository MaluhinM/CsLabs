using GameServer;
using System.Runtime.CompilerServices;

namespace ServerClocking;

class BenchmarkServer(IEnumerable<Player>? players = null, IEnumerable<Room>? rooms = null) : GameServer.GameServer(players, rooms)
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public Player? SearchPlayerInList(string login)
    {
        foreach (Player player in PlayersList)
        {
            if (player.Login == login)
                return player;
        }
        return null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public Player? SearchPlayerInDict(string login)
    {
        return PlayersDict.GetValueOrDefault(login);
    }
}

class ClockingTest
{
    public static void Main()
    {
        var players = PlayerFileLoader.Load("players.csv").ToList();
        BenchmarkServer benchmarkServer = new(players);

        var testCases = new (string Login, string Description)[]
        {
            (players[0].Login,                   "Начало списка"),
            (players[players.Count / 2].Login,   "Середина списка"),
            (players[^1].Login,                  "Конец списка"),
            ("NonExistentUser_12345",            "Отсутствующий игрок"),
        };

        foreach (var (login, description) in testCases)
        {
            Console.WriteLine($"\n=== {description}: '{login}' ===");
            Measure("list", () => benchmarkServer.SearchPlayerInList(login));
            Measure("dict", () => benchmarkServer.SearchPlayerInDict(login));
        }
    }

    private static void Measure(string label, Action action)
    {
        const int WarmUpIterations = 1000;
        const int BenchmarkIterations = 100000;

        for (int i = 0; i < WarmUpIterations; i++)
            action();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < BenchmarkIterations; i++)
            action();
        sw.Stop();

        Console.WriteLine($"  {label}: {sw.Elapsed.TotalMilliseconds:F3} мс");
    }
}
