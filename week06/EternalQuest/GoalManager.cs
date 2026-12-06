using System.ComponentModel.Design;
using System.Data.Common;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Transactions;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    private string _title;
    private static readonly SortedDictionary<int, string> _titlesDict = new SortedDictionary<int, string>()
    {
        [0] = "Dirt Crumb",
        [50] = "Half a Worm",
        [100] = "Earthworm",
        [150] = "Inchworm with Ambition",
        [200] = "Mild Dirtcrawler",
        [300] = "(Please no salt) of the Earth",
        [500] = "Experienced Apple Explorer",
        [700] = "Wormployee of the Month",
        [1000] = "Supreme Dirt Noodle",
    };


    public GoalManager()
    {
        _score = 0;
        _title = "";
    }


    public void Start()
    {
        string input = "";

        while (input != "7")
        {
            DisplayPlayerInfo();

            if (_title == "")
            {
                Console.WriteLine("Start earning points to earn a title!");
            }
            else
            {
                Console.WriteLine($"Your title is: '{_title}'");
            }
            Console.WriteLine();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Titles Menu");
            Console.WriteLine("  7. Quit");

            Console.Write("Select a choice from the menu: ");
            input = Console.ReadLine();

            if (input == "1")
            {
                Console.Clear();

                CreateGoal();

                Console.Clear();
            }
            else if (input == "2")
            {
                Console.Clear();

                Console.WriteLine("The goals are:");
                ListGoalDetails();

                Console.WriteLine("");
            }
            else if (input == "3")
            {
                SaveGoals();

                Console.Clear();
            }
            else if (input == "4")
            {
                LoadGoals();

                Console.Clear();
            }
            else if (input == "5")
            {
                Console.Clear();

                RecordEvent();

                Console.WriteLine("");
            }
            else if (input == "6")
            {
                Console.Clear();

                DisplayTitleMenu();
            }
            else
            {
                Console.Clear();
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void ListGoalNames()
    {
        int identifier = 1;

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{identifier}. {goal.GetShortName()}");
            identifier++;
        }
    }

    public void ListGoalDetails()
    {
        int identifier = 1;

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{identifier}. {goal.GetDetailsString()}");
            identifier++;
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");
        string input = Console.ReadLine();


        Console.Write("What is the name of your goal? ");
        string goalName = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string goalDescription = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int goalPoints = int.Parse(Console.ReadLine());

        if (input == "1")
        {
            _goals.Add(new SimpleGoal(goalName, goalDescription, goalPoints));
        }
        else if (input == "2")
        {
            _goals.Add(new EternalGoal(goalName, goalDescription, goalPoints));
        }
        else if (input == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int goalTarget = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int goalBonus = int.Parse(Console.ReadLine());

            _goals.Add(new ChecklistGoal(goalName, goalDescription, goalPoints, goalTarget, goalBonus));
        }
    }

    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        ListGoalNames();

        Console.Write("Which goal did you accomplish? ");
        int goalNumber = int.Parse(Console.ReadLine());
        Console.WriteLine("");

        Goal targetGoal = _goals[goalNumber - 1];
        int pointsEarned = targetGoal.RecordEvent();

        _score += pointsEarned;
        Console.WriteLine($"You now have {_score} points.");

        if (_score > 0 && _title == "")
        {
            _title = _titlesDict.ElementAt(0).Value;
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            outputFile.WriteLine(_title);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }

    public void LoadGoals()
    {
        _goals.Clear();

        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        string[] lines = System.IO.File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);
        _title = lines[1];

        for (int i = 2; i < lines.Length; i++)
        {
            string line = lines[i];

            string cleanLine = line.Split(":")[1];
            string[] parts = cleanLine.Split(",");

            string goalClass = line.Split(":")[0];
            string shortName = parts[0];
            string description = parts[1];
            int points = int.Parse(parts[2]);

            if (goalClass == "SimpleGoal")
            {
                bool isComplete = bool.Parse(parts[3]);

                _goals.Add(new SimpleGoal(shortName, description, points, isComplete));
            }
            else if (goalClass == "EternalGoal")
            {
                _goals.Add(new EternalGoal(shortName, description, points));
            }
            else if (goalClass == "ChecklistGoal")
            {
                int target = int.Parse(parts[4]);
                int bonus = int.Parse(parts[3]);
                int amountCompleted = int.Parse(parts[5]);

                _goals.Add(new ChecklistGoal(shortName, description, points, target, bonus, amountCompleted));
            }
        }
    }

    private void SetTitle(string title)
    {
        _title = title;
    }

    private void DisplayTitleMenu()
    {
        string input = "";

        while (input != "0")
        {
            Console.WriteLine($"Your current title is: '{_title}'");
            Console.WriteLine("");

            int identifier = 1;

            Console.WriteLine("All titles:");
            foreach (KeyValuePair<int, string> pair in _titlesDict)
            {
                if (_score < pair.Key)
                {
                    Console.WriteLine($"{identifier}.    {pair.Value} - {pair.Key} points");
                }
                else
                {
                    if (_title == pair.Value)
                    {
                        Console.WriteLine($"{identifier}. [X] {pair.Value} - {pair.Key} points");
                    }
                    else
                    {
                        Console.WriteLine($"{identifier}. [ ] {pair.Value} - {pair.Key} points");
                    }
                }

                identifier++;
            }

            Console.Write("Which title would you like? (Enter '0' to leave): ");
            input = Console.ReadLine();

            if (int.Parse(input) >= 1 && int.Parse(input) <= _titlesDict.Count)
            {
                KeyValuePair<int, string> selectedPair = _titlesDict.ElementAt(int.Parse(input) - 1);
                if (_score >= selectedPair.Key)
                {
                    _title = selectedPair.Value;
                }
            }

            Console.Clear();
        }
    }
}