public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;
    
    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
        
    }

    // Classes
    protected string ShortName => _shortName;
    protected string Description => _description;
    public int Points => _points;

    public abstract bool IsComplete();

    public abstract void RecordEvent();

    public abstract string GetDetailsString();

    public abstract string GetStringRepresentation();
}