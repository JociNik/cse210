public class SwimmingActivity : Activity
{
    private int _laps;

    public SwimmingActivity(DateTime date, int length, int laps) : base(date, length, "Swimming")
    {
        _laps = laps;
    }

    public override double CalculateDistance()
    {
        return _laps * (double)50 / 1000;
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