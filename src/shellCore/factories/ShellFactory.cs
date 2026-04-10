using src.commands.implementations;
using src.commands.interfaces;
using src.commands.resolvers;
using src.shellCore.implementations;
using src.shellCore.interfaces;

namespace src.shellCore.factories;

public class ShellFactory
{
    public static IShell CreateShell()
    {
        var commands = new IShellCommand[]
        {
            new ExitCommand(),
            new EchoCommand(),
            new TypeCommand(new PathResolver()),
            new ExecutableCommand(new PathResolver())
        };

        return new Shell(commands);
    }
}
