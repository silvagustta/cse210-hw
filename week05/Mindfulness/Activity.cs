using System;
using System.Threading;
using System.Collections.Generic;
public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    public Activity(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }

    protected void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.WriteLine(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        Console.Write("How long, in seconds, would you like for your session? ");
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
    }

    protected void ShowSpinner(int seconds)
    {
        List<string> animation = new List<string>
    {
        "|", "/", "-", "\\"
    };

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < seconds)
        {
            foreach (string item in animation)
            {
                Console.Write(item);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }

    protected void ShowSpinner(int seconds)
    {
        List<string> animation = new List<string>
    {
        "|", "/", "-", "\\"
    };

        DateTime startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < seconds)
        {
            foreach (string item in animation)
            {
                Console.Write(item);
                Thread.Sleep(250);
                Console.Write("\b \b");
            }
        }
    }
}

