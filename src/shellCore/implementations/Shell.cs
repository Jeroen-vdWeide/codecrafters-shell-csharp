using src.commands.interfaces;
using src.shellCore.interfaces;

namespace src.shellCore.implementations;

public class Shell : IShell
{
    private readonly IList<IShellCommand> _commands;
    public Shell(IList<IShellCommand> commands)
    {
        _commands = commands;
    }

    public void Run()
    {
        while (true)
        {
            Console.Write("$ ");
            var input = Console.ReadLine();
            if (input == null)
            {
                return;
            }

            var command = _commands.First(c => c.CanHandle(input));
            command.Execute(input);
        }
    }
}
