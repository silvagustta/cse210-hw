using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        int option = 0;

        while (option != 6)
        {
            Console.WriteLine("\nEternal Quest");
            Console.WriteLine("--------------------");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Display Score");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Quit");
            Console.Write("Select an option: ");

            option = int.Parse(Console.ReadLine());
        }
    }
}