public abstract class Activity
{
    private DateTime _date;
    protected int _length;
    private string _activityName;

    protected Activity(DateTime date, int length, string activityName)
    {
        _date = date;
        _length = length;
        _activityName = activityName;
    }

    public abstract double CalculateDistance();
    public abstract double CalculateSpeed();
    public abstract double CalculatePace();
    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {_activityName} ({_length} min): Distance {CalculateDistance():0.##} km, Speed: {CalculateSpeed():0.##} kph, Pace: {CalculatePace():0.##} min per km";
    }
}