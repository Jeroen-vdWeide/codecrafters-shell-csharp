using System.Diagnostics;

namespace src.shellCore.factories;

internal class StartInfoFactory
{
    public static ProcessStartInfo CreateStartInfo(string command, string path, string[] args)
    {
        var commandLine = BuildCommandLine(command, path, args);
        var shell = GetShell();
        var shellArgs = GetShellArguments(commandLine);

        return new ProcessStartInfo
        {
            FileName = shell,
            Arguments = shellArgs,
            UseShellExecute = false
        };
    }

    private static string BuildCommandLine(string command, string path, string[] args)
    {
        var allArgs = string.Join(" ", args);

        if (OperatingSystem.IsWindows())
        {
            return $"\"{path}\" {allArgs}";
        }

        return $"exec -a \"{command}\" \"{path}\" {allArgs}";
    }

    private static string GetShell()
    {
        return OperatingSystem.IsWindows() ? "cmd.exe" : "/bin/sh";
    }

    private static string GetShellArguments(string commandLine)
    {
        if (OperatingSystem.IsWindows())
        {
            return $"/c \"{commandLine}\"";
        }

        return $"-c \"{commandLine}\"";
    }
}