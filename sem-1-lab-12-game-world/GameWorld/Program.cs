using GameReplay;

namespace GameWorld;

internal class Program
{
    private static void Main()
    {
        World world = World.Load("world.txt");

        var scenario = File.ReadAllLines("interactions.txt")
            .Select(line =>
            {
                string[] parts = line.Split('|');
                return (int.Parse(parts[0]), int.Parse(parts[1]));
            });

        var session = new GameSession(world, scenario);
        ReplayScreen.Run(session);
    }
}