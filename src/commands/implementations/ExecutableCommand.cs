using System.Diagnostics;
using src.commands.interfaces;
using src.commands.resolvers;

namespace src.commands.implementations;

public class ExecutableCommand : IShellCommand
{
    private readonly IPathResolver _pathResolver;

    public ExecutableCommand(IPathResolver pathResolver)
    {
        _pathResolver = pathResolver;
    }
    public bool CanHandle(string input) => true;

    public void Execute(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return;
        }

        var command = parts[0];
        var args = parts.Skip(1);

        var path = _pathResolver.FindExecutable(command);
        if (path == null)
        {
            Console.WriteLine($"{command}: command not found");
            return;
        }

        var allArgs = string.Join(" ", args);
        var commandLine = OperatingSystem.IsWindows() ? $"\"{path}\" {allArgs}" : $"exec -a \"{command}\" \"{path}\" {allArgs}";
        var shell = OperatingSystem.IsWindows() ? "cmd.exe" : "/bin/sh";
        var shellArgs = OperatingSystem.IsWindows() ? $"/c \"{commandLine}\"" : $"-c \"{commandLine}\"";

        var startInfo = new ProcessStartInfo { FileName = shell, Arguments = shellArgs, UseShellExecute = false };

        var process = Process.Start(startInfo);
        process?.WaitForExit();
    }
}