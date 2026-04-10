namespace src.commands.resolvers;

public class PathResolver : IPathResolver
{
    public string? FindExecutable(string command)
    {
        var paths = Environment.GetEnvironmentVariable("PATH")?
                        .Split(Path.PathSeparator) ?? [];

        foreach (var directory in paths)
        {
            var fullPath = Path.Combine(directory, command);

            if (!File.Exists(fullPath))
                continue;

            if (IsExecutable(fullPath))
                return fullPath;
        }

        return null;
    }

    private static bool IsExecutable(string path)
    {
        if (OperatingSystem.IsWindows())
        {
            return true;
        }

        var unixFileMode = File.GetUnixFileMode(path);

        return (unixFileMode & (UnixFileMode.UserExecute |
                                UnixFileMode.GroupExecute |
                                UnixFileMode.OtherExecute)) != 0;
    }
}