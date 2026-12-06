using System;
using System.IO;
class Program
{
    static int ReadInt(string message)
    {
        int number;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Please enter a valid number: ");
        }

        return number;
    }
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        int option = 0;

        while (option != 7)
        {
            Console.WriteLine("\nEternal Quest");
            Console.WriteLine("--------------------");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Display Score");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");
            Console.Write("Select an option: ");

            option = ReadInt("Select an option: ");

            switch (option)
            {
                case 1:
                    Console.WriteLine("\nWhat type of goal would you like to create?");
                    Console.WriteLine("1. Simple Goal");
                    Console.WriteLine("2. Eternal Goal");
                    Console.WriteLine("3. Checklist Goal");

                    int goalType = ReadInt("Select a goal type: ");
                    if (goalType < 1 || goalType > 3)
                    {
                        Console.WriteLine("Invalid goal type.");
                        break;
                    }

                    Console.Write("Enter the goal name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter the goal description: ");
                    string description = Console.ReadLine();

                    int points = ReadInt("Enter the points: ");

                    Goal goal;

                    if (goalType == 1)
                    {
                        goal = new SimpleGoal(name, description, points);
                    }
                    else if (goalType == 2)
                    {
                        goal = new EternalGoal(name, description, points);
                    }
                    else if (goalType == 3)
                    {
                        int target = ReadInt("How many times must you complete this goal? ");
                        int bonus = ReadInt("How many bonus points will you receive? ");

                        goal = new ChecklistGoal(name, description, points, target, bonus);
                    }
                    else
                    {
                        Console.WriteLine("Invalid goal type.");
                        break;
                    }

                    manager.AddGoal(goal);

                    Console.WriteLine("Goal created successfully!");
                    break;

                case 2:
                    manager.DisplayGoals();
                    break;

                case 3:
                    if (manager.GoalCount > 0)
                    {
                        int goalNumber = ReadInt("Which goal did you accomplish? ");

                        if (goalNumber >= 1 && goalNumber <= manager.GoalCount)
                        {
                            manager.RecordEvent(goalNumber - 1);
                        }
                        else
                        {
                            Console.WriteLine("Invalid goal number.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You don't have any goals yet.");
                    }

                    break;

                case 4:
                    manager.DisplayScore();
                    break;

                case 5:
                    manager.SaveGoals("goals.txt");
                    Console.WriteLine("Goals saved successfully!");
                    break;

                case 6:
                    if (File.Exists("goals.txt"))
                    {
                        manager.LoadGoals("goals.txt");
                        Console.WriteLine("Goals loaded successfully!");
                    }
                    else
                    {
                        Console.WriteLine("No saved goals found.");
                    }
                    break;

                case 7:
                    Console.WriteLine("See you next time, adventurer!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }

    }
}