using System;
using Microsoft.VisualBasic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("My first video", "JohnTheGOAT", 30);
        video1.AddComment("Jeff", "Hey John, nice video.");
        video1.AddComment("Sarah", "Song name?");
        video1.AddComment("Kiki", "SONG: DARUDE - SANDSTORM");
        videos.Add(video1);

        Video video2 = new Video("CREEPYPASTA: CHIIKAWA'S NIGHTMARE", "LadyFraser", 240);
        video2.AddComment("Jeff", "Scary...");
        video2.AddComment("Sarah", "Song name?");
        video2.AddComment("Kiki", "Wait... the dog was the killer all along? :0");
        videos.Add(video2);

        Video video3 = new Video("how 2 find song name from youtube video", "Kiki", 60);
        video3.AddComment("Jeff", "I will definitely send this to Sarah");
        video3.AddComment("Sarah", "Finally, a useful video!");
        video3.AddComment("Kiki", "Pls follow me on ig: @kiki22_");
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}