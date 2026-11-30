using System;
using System.Threading;
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflection activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity(
        "Breathing Activity",
        "This activity will help you relax by guiding your breathing.",
        0
    );

                    breathing.DisplayStartingMessage();

                    Console.Write("How long, in seconds, would you like for your session? ");
                    int duration = int.Parse(Console.ReadLine());

                    breathing = new BreathingActivity(
                        "Breathing Activity",
                        "This activity will help you relax by guiding your breathing.",
                        duration
                    );

                    breathing.RunActivity();
                    breathing.DisplayEndingMessage();

                    Thread.Sleep(3000);
                    break;

                case "2":
                    Console.WriteLine("Starting Reflection Activity...");
                    break;

                case "3":
                    Console.WriteLine("Starting Listing Activity...");
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}