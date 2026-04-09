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
            Console.WriteLine($"{command}: command not found");
        }
    }
}
