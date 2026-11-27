using System.ComponentModel.DataAnnotations;

public class Comment
{
    private string _author;
    private string _text;

    public void Display()
    {
        Console.WriteLine($"'{_author}' says:");
        Console.WriteLine($"{_text}");
        Console.WriteLine($"");
    }

    public Comment(string author, string text)
    {
        _author = author;
        _text = text;
    }
}