using System;

public class Reflecting : Activity
{
    private readonly Random _random = new Random();
    private string _description;
    private List<string> _prompts;
    private List <string> _reflectionquestions;

    public Reflecting() : base(
        "Reflecting Activity",
        "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.",
        "Excellent work!")
    {
        _description = "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.";

         _prompts = new List<string>
         {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
         };

         _reflectionquestions = new List<string>
         {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.Clear();

        string prompt = GetRandomPrompt();

        Console.WriteLine($"Answer the following prompt: {prompt}");
        Console.WriteLine("\nPlease press enter when ready.");
        Console.ReadLine();

        string question = GetRandomQuestion();

        Console.WriteLine($"Reflect on the following: {question}");

        Console.WriteLine($"\n Take {_duration} sections to reflect your answer.");
        ShowSpinner(int.Parse(_duration));

        Console.Write("\nAnswer: ");
        string answer = Console.ReadLine();


        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        return _prompts[_random.Next(_prompts.Count)];
    }

    private string GetRandomQuestion()
    {
        return _reflectionquestions[_random.Next(_reflectionquestions.Count)];
    }

    private void ShowSpinner(int seconds)
    {
        char[] spinner = { '|', '/', '-', '\\' };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(spinner[index]);
            System.Threading.Thread.Sleep(100);
            Console.Write("\b ");
            index = (index + 1) % spinner.Length;
        }
    }

}