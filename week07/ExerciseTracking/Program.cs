using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> myActivities = new List<Activity>();

        myActivities.Add(new RunningActivity(DateTime.Now, 30, 4.8));
        myActivities.Add(new SwimmingActivity(DateTime.Now, 15, 5));
        myActivities.Add(new CyclingActivity(DateTime.Now, 40, 30.5));

        foreach (Activity activity in myActivities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}