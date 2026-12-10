public abstract class Activity
{
    private DateTime _date;
    private int _length;

    public Activity(DateTime date, int length)
    {
        _date = date;
        _length = length;
    }

    protected DateTime Date
    {
        get { return _date; }
    }

    protected int Length
    {
        get { return _length; }
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{Date:dd MM yyyy} {GetType().Name} ({Length} min): " +
        $"Distance {GetDistance():0.0} miles, " +
        $"Speed {GetSpeed():0.0} mph, " +
        $"{GetPace():0.0} min per mile";
    }
}