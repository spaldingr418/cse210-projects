using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<Goal> _goals = new List<Goal>();
    static int _score = 0;
    const string FileName = "EternalQuest.txt";

    static void Main(string[] args)
    {
        LoadGoals();

        string menu = "";

        while (menu != "5")
        {
            Console.WriteLine("\nEternal Quest Goal Tracker");
            Console.WriteLine($"Current Score: {_score}");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Report Completed Goal");
            Console.WriteLine("5. Quit");

            Console.Write("\nChoose an option: ");
            menu = Console.ReadLine();

            switch (menu)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoals();
                    break;
                
                case "3":
                    SaveGoals();
                    break;

                case "4":
                    RecordEvent();
                    break;
                
                case "5":
                    SaveGoals();
                    Console.WriteLine("Saved. See you next time!");
                    break;

                default:
                    Console.WriteLine("Please choose a valid option.");
                    break;
            }
        }
    }

    static void CreateGoal()
    {
        Console.Write("\nPlease enter your goal: ");
        string task = Console.ReadLine();

        Console.WriteLine("\nChoose category:");
        Console.WriteLine("1. Lifestyle");
        Console.WriteLine("2. Mental Health");
        Console.WriteLine("3. Physical Health");
        Console.WriteLine("4. Spiritual Health");

        Console.Write("\nSelection: ");
        string category = Console.ReadLine();

        Goal goal = null;

        switch (category)
        {
            case "1":
                goal = new Lifestyle(task, false);
                break;

            case "2":
                goal = new Mental(task, false);
                break;
            
            case "3":
                goal = new Physical(task, false);
                break;
            
            case "4":
                goal = new Spiritual(task, false);
                break;
            
            default:
                Console.WriteLine("Invalid option.");
                return;
        }

        _goals.Add(goal);

        Console.WriteLine($"Goal {goal.GetName()} created.");
    }

    static void ListGoals()
    {
        Console.WriteLine("\nGoals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("\nUh oh, no goals have been created.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.WriteLine();
    }

    static void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nUh oh, no goals to do.");
            return;
        }

        ListGoals();

        Console.Write("\nWhich goal did you complete? ");

        if (!int.TryParse(Console.ReadLine(), out int selection))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        int index = selection - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int pointsEarned = _goals[index].RecordEvent();
        _score += pointsEarned;

        if (pointsEarned > 0)
        {
            Console.WriteLine($"Congrats! You earned {pointsEarned} points!");
        }
    }

    static void SaveGoals()
    {
        using(StreamWriter output = new StreamWriter(FileName))
        {
            Console.WriteLine($"Saving {_goals.Count} goals.");
            output.WriteLine($"Score|{_score}");

            foreach (Goal goal in _goals)
            {
                output.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals Saved.");
    }

    static void LoadGoals()
    {
        if (!File.Exists(FileName))
        {
            return;
        }

        string[] lines = File.ReadAllLines(FileName);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts[0] == "score")
            {
                _score = int.Parse(parts[1]);
                continue;
            }

            Goal goal = null;

            switch (parts[0])
            {
                case "Lifestyle":
                    goal = new Lifestyle(parts[1], bool.Parse(parts[2]));
                    break;
                
                case "Mental":
                    goal = new Mental(parts[1], bool.Parse(parts[2]));
                    break;

                case "Physical":
                    goal = new Physical(parts[1], bool.Parse(parts[2]));
                    break;

                case "Spiritual":
                    goal = new Spiritual(parts[1], bool.Parse(parts[2]));
                    break;
            }

            if (goal != null)
            {
                _goals.Add(goal);
            }
        }

        Console.WriteLine("Goals loaded.");
    }
}