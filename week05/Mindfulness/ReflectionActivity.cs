using System.Threading;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something truly selfless.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you overcame a difficult challenge."
    };

    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "How did you feel when it was complete?",
        "What did you learn from this experience?",
        "How can you use this experience in the future?",
        "What made this experience special?"
    };

    public ReflectionActivity(string name, string description, int duration)
        : base(name, description, duration)
    {
    }

    public void RunActivity()
    {
        Console.WriteLine("Get ready...");
        Thread.Sleep(3000);

        Console.WriteLine("Consider the following prompt:");

        Random random = new Random();
        int index = random.Next(_prompts.Count);
        string prompt = _prompts[index];
        Console.WriteLine(prompt);

        List<string> availableQuestions = new List<string>(_questions);
        int elapsedTime = 0;

        while (elapsedTime < _duration)
        {
            if (availableQuestions.Count == 0)
            {
                availableQuestions = new List<string>(_questions);
            }

            int questionIndex = random.Next(availableQuestions.Count);
            string question = availableQuestions[questionIndex];

            Console.WriteLine(question);

            availableQuestions.RemoveAt(questionIndex);
            Thread.Sleep(5000);

            elapsedTime += 5;
        }
    }
}