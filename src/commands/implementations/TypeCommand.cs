using src.commands.interfaces;
using src.commands.resolvers;

namespace src.commands.implementations;

public class TypeCommand : IShellCommand
{
    private readonly IPathResolver _pathResolver;
    private static readonly HashSet<string> _builtins = ["exit", "echo", "type"];
    public TypeCommand(IPathResolver pathResolver)
    {
        _pathResolver = pathResolver;
    }
    public bool CanHandle(string input) => input.StartsWith("type ");

    public void Execute(string input)
    {
        var command = input[5..]; 
        if (_builtins.Contains(command))
        {
            Console.WriteLine($"{command} is is a shell builtin");
            return;
        }

        var path = _pathResolver.FindExecutable(command);
        if (path != null)
        {
            Console.WriteLine($"{command} is {path}");
        }
        else
        {
            Console.WriteLine($"{command}: not found");
        }
    }
}