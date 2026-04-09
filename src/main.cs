class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");

            var command = Console.ReadLine();
            if (command == "exit")
            {
                return;
            }
            else if (command != null && command.StartsWith("echo "))
            {
                Console.WriteLine(command[5..]);
            }
            else
            {
                Console.WriteLine($"{command}: command not found");
            }
        }
    }
}
