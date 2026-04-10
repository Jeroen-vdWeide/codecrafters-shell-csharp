using src.commands.interfaces;

namespace src.commands.implementations;

public class ExitCommand : IShellCommand
{
    public bool CanHandle(string input) => input == "exit";

    public void Execute(string input)
    {
        Environment.Exit(0);
    }
}