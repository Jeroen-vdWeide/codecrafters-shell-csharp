namespace src.commands.resolvers;

public interface IPathResolver
{
    string? FindExecutable(string command);
}