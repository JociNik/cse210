public class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private int _timesDone;

    protected Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
        _timesDone = 0;
    }

    protected void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.\n");
        Console.WriteLine($"{_description}\n");

        Console.Write("How long, in seconds, would you like for your session? ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            _duration = number;
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner();
        Console.WriteLine("");
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("Well done!!");
        _timesDone++;
        ShowSpinner();
        Console.WriteLine("");
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        Console.WriteLine($"You have completed the {_name} {_timesDone} times this session!");
        ShowSpinner();
        Console.Clear();
    }

    protected void ShowSpinner(int seconds = 5)
    {
        char[] frames = { '|', '/', '-', '\\' };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int frameIndex = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(frames[frameIndex]);
            Thread.Sleep(250);
            Console.Write("\b \b");

            frameIndex = (frameIndex + 1) % frames.Length;
        }
    }

    protected void ShowCountDown(int seconds = 5)
    {
        int countDown = seconds;
        Console.Write(countDown);
        while (countDown > 0)
        {
            Thread.Sleep(1000);
            countDown--;

            Console.Write("\b \b");
            Console.Write(countDown);
        }

        Console.Write("\b \b");
    }

    protected int GetDuration()
    {
        return _duration;
    }

    public int GetTimesDone()
    {
        return _timesDone;
    }
}