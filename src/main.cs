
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
                    var directories = Environment.GetEnvironmentVariable("PATH")?
                                        .Split(Path.PathSeparator) ?? [];
                    var commandFound = false;
                    foreach (string directory in directories) 
                    {
                        var fullPath = Path.Combine(directory, command[5..]);
                        var fileExists = File.Exists(fullPath);
                        if (fileExists) 
                        {
                            var isExecutable = false;
                            if (!OperatingSystem.IsWindows()) 
                            {
                                var unixFileMode = File.GetUnixFileMode(fullPath);
                                isExecutable = (unixFileMode & (UnixFileMode.UserExecute |
                                                            UnixFileMode.GroupExecute |
                                                            UnixFileMode.OtherExecute)) != 0;
                            }

                            if (isExecutable) 
                            {
                                Console.WriteLine($"{command[5..]} is {fullPath}");
                                commandFound = true;
                                break;
                            }
                        }
                    }

                    if (!commandFound) 
                    {
                        Console.WriteLine($"{command[5..]}: not found");
                    }
                }
            }
            else
            {
                Console.WriteLine($"{command}: command not found");
            }
        }
    }
}
 