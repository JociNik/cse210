public class CyclingActivity : Activity
{
    private double _speed;

    public CyclingActivity(DateTime date, int length, double speed) : base(date, length, "Cycling")
    {
        _speed = speed;
    }

    public override double CalculateDistance()
    {
        return _speed / 60 * _length;
    }

    public override double CalculateSpeed()
    {
        return _speed;
    }

    public override double CalculatePace()
    {
        return _length / CalculateDistance();
    }
}