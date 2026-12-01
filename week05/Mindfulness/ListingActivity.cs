using System.IO.Pipelines;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts = new List<string>();

    public ListingActivity() : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _count = 0;

        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("List as many responses you can to the following prompt:");
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.Write("You may begin in: ");
        ShowCountDown();
        Console.WriteLine("");

        _count = GetListFromUser().Count;
        Console.WriteLine($"You listed {_count} items!");
        Console.WriteLine("");

        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        Random randomGenerator = new Random();
        return _prompts[randomGenerator.Next(0, _prompts.Count)];
    }

    private List<string> GetListFromUser()
    {
        List<string> returnList = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            returnList.Add(Console.ReadLine());
        }

        return returnList;
    }
}