using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Reflection;

public class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments = new List<Comment>();

    private int GetCommentsCount()
    {
        return _comments.Count;
    }

    public void AddComment(string author, string text)
    {
        _comments.Add(new Comment(author, text));
    }

    public void Display()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length: {_length} seconds");
        Console.WriteLine($"Total comments: {GetCommentsCount()}");
        Console.WriteLine($"");
        Console.WriteLine($"- COMMENTS -");

        foreach (Comment comment in _comments)
        {
            comment.Display();
        }
    }

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }
}