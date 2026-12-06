using System;
public class Activity
{
    protected string _name;
    protected string _begin;
    protected string _duration;
    protected string _end;
    
    public Activity(string name, string begin, string end)
    {
        _name = name;
        _begin = begin;
        _end = end;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine(_name);
        Console.WriteLine();
        Console.WriteLine(_begin);

        Console.Write("\nHow many seconds would you like for your duration? ");
        _duration = Console.ReadLine();
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine(_end);
    }

    public void ShowCountdown(int seconds)
    {
        for(int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}