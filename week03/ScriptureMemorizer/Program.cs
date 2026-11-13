/* EXCEEDING REQUIREMENTS:
The program now randomly picks a scripture from a dictionary called scriptureLibrary.*/

using System;

class Program
{
    private static readonly Dictionary<Reference, string> _scriptureLibrary = new()
    {
        { new Reference("Proverbs", 3, 5, 6), "Trust in the Lord with all thine heart and lean not unto thine own understanding; In all thy ways acknowledge him, and he shall direct thy paths." },
        { new Reference("John", 3, 16), "For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life." },
        { new Reference("2 Nephi", 32, 3), "Angels speak by the power of the Holy Ghost; wherefore, they speak the words of Christ. Wherefore, I said unto you, feast upon the words of Christ; for behold, the words of Christ will tell you all things what ye should do." },
        { new Reference("Moses", 1, 39), "For behold, this is my work and my glory— to bring to pass the immortality and eternal life of man." }
    };

    static void Main(string[] args)
    {
        Random randomGenerator = new();
        var entries = _scriptureLibrary.ToArray();
        var selected = entries[randomGenerator.Next(entries.Length)];

        Scripture scripture = new Scripture(selected.Key, selected.Value);

        string input = "";


        while (input != "quit")
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();
            Console.WriteLine("Press enter to continue or type 'quit' to finish:");
            input = Console.ReadLine();

            if (input == "")
            {
                if (scripture.IsCompletelyHidden()) { input = "quit"; }
                else
                {
                    scripture.HideRandomWords(3);
                }
            }
        }

    }
}