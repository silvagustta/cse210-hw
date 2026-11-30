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
                    {
                        Console.WriteLine("Starting Breathing Activity...");

                        Console.Write("How long, in seconds, would you like for your session? ");
                        int duration = int.Parse(Console.ReadLine());

                        BreathingActivity breathing = new BreathingActivity(
                            "Breathing Activity",
                            "This activity will help you relax by guiding your breathing.",
                            duration
                        );

                        breathing.DisplayStartingMessage();
                        breathing.RunActivity();
                        breathing.DisplayEndingMessage();

                        Thread.Sleep(3000);
                        break;
                    }

                case "2":
                    {
                        Console.WriteLine("Starting Reflection Activity...");

                        Console.Write("How long, in seconds, would you like for your session? ");
                        int duration = int.Parse(Console.ReadLine());

                        ReflectionActivity reflection = new ReflectionActivity(
                           "Reflection Activity",
                           "This activity will help you reflect on times in your life when you have shown strength and resilience.",
                           duration
                       );

                        reflection.DisplayStartingMessage();
                        reflection.RunActivity();
                        reflection.DisplayEndingMessage();

                        Thread.Sleep(3000);
                        break;
                    }

                case "3":
                    {
                        Console.Write("How long, in seconds, would you like for your session? ");
                        int duration = int.Parse(Console.ReadLine());

                        ListeningActivity listing = new ListeningActivity(
                            "Listing Activity",
                            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.",
                            duration
                        );

                        listing.DisplayStartingMessage();
                        listing.RunActivity();
                        listing.DisplayEndingMessage();

                        Thread.Sleep(3000);
                        break;
                    }
                case "4":
                    {
                        return;
                    }

                default:
                    {
                        Console.WriteLine("Invalid option. Please try again.");
                        Thread.Sleep(2000);
                        break;
                    }
            }
        }
    }
}