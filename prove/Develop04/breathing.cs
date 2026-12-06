using System;
public class Breathing : Activity
{
    private string _description;
    private string _task;

    public Breathing() : base(         
        "Breathing Activity",
        "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.", 
        "Excellent work!")
    {
        _description = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(double.Parse(_duration));

        while (DateTime.Now < endTime)
        {
            Console.WriteLine("\nBreathe in");
            ShowCountdown(5);

            Console.WriteLine("\nBreathe out");
            ShowCountdown(5);
        }

        DisplayEndingMessage();
    }

}