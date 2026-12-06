public class SimpleGoal : Goal
{
    private bool _isComplete;


    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _isComplete = false;
    }

    public SimpleGoal(string name, string description, int points, bool isComplete) : base(name, description, points)
    {
        _isComplete = isComplete;
    }


    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("You have already completed this goal.");
            return 0;
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {_points} points!");
            _isComplete = true;
            return _points;
        }
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{_shortName},{_description},{_points},{IsComplete()}";
    }
}