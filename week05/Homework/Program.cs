using System;

class Program
{
    static void Main(string[] args)
    {
        MathAssignment test = new MathAssignment("Sam Altom", "Division", "7.2", "20-24");
        Console.WriteLine(test.GetSummary());
        Console.WriteLine(test.GetHomeworkList());

        WritingAssignment test1 = new WritingAssignment("Jay Josh", "European History", "The Causes of existence");
        Console.WriteLine(test1.GetSummary());
        Console.WriteLine(test1.GetWritingInformation());
    }
}