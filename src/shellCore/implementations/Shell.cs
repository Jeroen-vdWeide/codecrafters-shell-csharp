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

            var commandHandled = false;
            foreach (var command in _commands)
            {
                if (command.CanHandle(input))
                {
                    command.Execute(input);
                    commandHandled = true;

                    break;
                }
            }

            if (!commandHandled)
            {
                Console.WriteLine($"{input}: command not found");
            }
        }
    }
}
