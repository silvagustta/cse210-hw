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

        int elapsedTime = 0;

        while (elapsedTime < _duration)
        {
            // breathe in
            Console.WriteLine("Breathe in...");
            ShowCountDown(5);

            // breathe out
            Console.WriteLine("Breathe out...");
            ShowCountDown(5);

            elapsedTime += 10;
        }
    }
}