using System;
using System.Collections.Generic;
using System.Threading;

public class ListeningActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?"
    };

    public ListeningActivity(string name, string description, int duration)
        : base(name, description, duration)
    {
    }

    public void RunActivity()
    {
        Console.WriteLine("Get ready...");
        Thread.Sleep(3000);

        Random random = new Random();
        int index = random.Next(_prompts.Count);

        Console.WriteLine(_prompts[index]);

        Console.WriteLine("Start listing your answer:");


        int count = 0;
        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < _duration)
        {
            Console.Write("> ");
            string answer = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(answer))
            {
                count++;
            }
        }

        Console.WriteLine($"You listed {count} items!");

    }
}