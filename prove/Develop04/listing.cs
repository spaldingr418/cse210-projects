using System;

public class Listing : Activity
{
    private string _description;
    private List<string> _prompts;

    public Listing() : base(
        "Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can.", 
        "Excellent work!")
    {
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can.";
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }
    public void Run()
    {
        DisplayStartingMessage();

        Console.Clear();

        string prompt = GetRandomPrompt();

        Console.WriteLine("\nList your answers to the following prompt: ");
        Console.WriteLine($"{prompt}");

        DateTime endTime = DateTime.Now.AddSeconds(double.Parse(_duration));

        while (DateTime.Now < endTime)
        {
            Console.Write("Answer: ");
            Console.ReadLine();
        }

        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        Random random = new Random();
        return _prompts[random.Next(_prompts.Count)];
    }
}