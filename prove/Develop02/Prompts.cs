using System;

public class Prompts
{
    public List<string> _listprompts = new List<string>
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What are you most proud of yourself for today?",
        "What would you say your themesong of the day would be?"
    };

    public Random _random = new Random();
    public string GetRandomPrompt()
    {
        return _listprompts[_random.Next(_listprompts.Count)];  
    }
    }