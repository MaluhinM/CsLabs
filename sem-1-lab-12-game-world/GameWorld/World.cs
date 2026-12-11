namespace GameWorld;

public class World
{
    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }
    public GameObject?[,] Objects { get; }

    private readonly char[,] _terrain;
    public int PlayerX { get; private set; }
    public int PlayerY { get; private set; }

    private World(int width, int height, Player player)
    {
        Width = width;
        Height = height;
        Player = player;
        Objects = new GameObject?[height, width];
        _terrain = new char[height, width];
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] sizeParts = lines[0].Split('|');
        int width = int.Parse(sizeParts[0]);
        int height = int.Parse(sizeParts[1]);

        Player player = new(30);
        World world = new(width, height, player);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            for (int x = 0; x < width; x++)
            {
                char c = row[x];
                world._terrain[y, x] = (c == 'P') ? '.' : c;

                if (c == 'P')
                {
                    world.PlayerX = x;
                    world.PlayerY = y;
                }
                else if (c == 'M')
                    world.Objects[y, x] = new Monster(x, y);
                else if (c == 'F')
                    world.Objects[y, x] = new Campfire(x, y);
                else if (c == 'C')
                    world.Objects[y, x] = new Chest(x, y);
                else if (c == 'T')
                    world.Objects[y, x] = new Trap(x, y);
            }
        }

        return world;
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return null;
        return Objects[y, x];
    }

    public char GetTerrainAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return ' ';
        return _terrain[y, x];
    }
}