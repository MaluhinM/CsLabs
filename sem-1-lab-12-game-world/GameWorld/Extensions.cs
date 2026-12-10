using System.Text;

namespace GameWorld.Extensions;

public static class TextExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, int x, int y, string result)
    {
        builder.AppendLine($"Ход {step}: ({x}, {y}) - {result}");
    }
}