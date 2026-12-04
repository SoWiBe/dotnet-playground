namespace Dotnet.Playground.SourceCodeExploration.BestPractices;

public class CLR
{
    private static object OneStatement(Stream stream, Char charToFind)
    {
        return (charToFind + ": " + stream.GetType() + String.Empty + (stream.Position + 512M))
            .Where(c => c == charToFind).ToArray();
    }
}