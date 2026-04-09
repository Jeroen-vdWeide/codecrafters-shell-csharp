using System.Runtime.CompilerServices;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");

            var command = Console.ReadLine();
            if (command == null)
            {
                return;
            }

            if (command == "exit")
            {
                return;
            }
            else if (command.StartsWith("echo "))
            {
                Console.WriteLine(command[5..]);
            }
            else if (command.StartsWith("type "))
            {
                if (command[5..] == "exit" || command[5..] == "echo" || command[5..] == "type")
                {
                    Console.WriteLine($"{command[5..]} is a shell builtin");
                }
                else
                {
                    Console.WriteLine($"{command[5..]}: not found");
                }
            }
            else
            {
                Console.WriteLine($"{command}: command not found");
            }
        }
    }
}
