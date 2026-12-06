/* EXCEEDING REQUIREMENTS:
The program now lets the user choose a title based on their overall score.
The title is shown in the main menu and there is a dedicated menu for choosing a title. */

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}