using System.Threading;

public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description, int duration)
    : base(name, description, duration)
    {
    }

    public void RunActivity()
    {
        Console.WriteLine("Get ready...");

        Thread.Sleep(3000);
        Console.WriteLine("Breathe in...");
        ShowCountDown(5);

        Console.WriteLine("Breathe out...");
        ShowCountDown(5);
    }
}