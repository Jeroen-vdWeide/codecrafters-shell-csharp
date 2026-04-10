namespace src.commands.interfaces;

public interface IShellCommand
{
    bool CanHandle(string input);
    void Execute(string input);
}
