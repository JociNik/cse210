/* EXCEEDING REQUIREMENTS:
The program now keeps track of how many times the user completed each activity in one session and displays it after finishing the activity and in the main menu. */

using System;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();
        string input = "";

        while (input != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            if (breathingActivity.GetTimesDone() > 0)
            {
                Console.WriteLine($"  1. Start Breathing Activity    (Done {breathingActivity.GetTimesDone()} times)");
            }
            else
            {
                Console.WriteLine("  1. Start Breathing Activity");
            }
            if (reflectingActivity.GetTimesDone() > 0)
            {
                Console.WriteLine($"  2. Start Reflection Activity   (Done {reflectingActivity.GetTimesDone()} times)");
            }
            else
            {
                Console.WriteLine("  2. Start Reflection Activity");
            }
            if (listingActivity.GetTimesDone() > 0)
            {
                Console.WriteLine($"  3. Start Listing Activity      (Done {listingActivity.GetTimesDone()} times)");
            }
            else
            {
                Console.WriteLine("  3. Start Listing Activity");
            }
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            input = Console.ReadLine();

            if (input == "1")
            {
                breathingActivity.Run();
            }

            if (input == "2")
            {
                reflectingActivity.Run();
            }

            if (input == "3")
            {
                listingActivity.Run();
            }
        }
    }
}