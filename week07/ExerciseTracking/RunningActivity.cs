public class RunningActivity : Activity
{
    private double _distance;

    public RunningActivity(DateTime date, int length, double distance) : base(date, length, "Running")
    {
        _distance = distance;
    }

    public override double CalculateDistance()
    {
        return _distance;
    }

    public override double CalculateSpeed()
    {
        return CalculateDistance() / _length * 60;
    }

    public override double CalculatePace()
    {
        return _length / CalculateDistance();
    }
}