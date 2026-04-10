using src.commands.interfaces;

namespace src.commands.implementations;

public class EchoCommand : IShellCommand
{
    public bool CanHandle(string input) => input.StartsWith("echo ");

    public void Execute(string input)
    {
        Console.WriteLine(input[5..]);
    }
}