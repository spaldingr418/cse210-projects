using System;

class Program
{
    static void Main(string[] args)
    {
        List<Exercise> exercises = new List<Exercise>();
        bool running = true;

        while (running)
        {
            Console.Clear();
            DisplayFitnessLevel(exercises);

            Console.WriteLine("\nExercise Tracker");
            Console.WriteLine("1. Add Cycling Workout");
            Console.WriteLine("2. Add Running Workout");
            Console.WriteLine("3. Add Strength Workout");
            Console.WriteLine("4. Add Swimming Workout");
            Console.WriteLine("5. Display Exercise Summary");
            Console.WriteLine("6. Quit");
            
            Console.Write("Choose an option: ");

            string option = Console.ReadLine();
            switch (option)
            {
                case "1":
                    AddCycling(exercises);
                    break;
                
                case "2":
                    AddRunning(exercises);
                    break;
                
                case "3":
                    AddStrength(exercises);
                    break;
                
                case "4":
                    AddSwimming(exercises);
                    break;
                
                case "5":
                    DisplayExercises(exercises);
                    break;
                
                 case "6":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Please choose again.");
                    Pause();
                    break;
            }
        }
    }

    static void DisplayFitnessLevel(List<Exercise> exercises)
    {
        Console.WriteLine("Fitness Level");

        if (exercises.Count == 0)
        {
            Console.WriteLine("Newbie");
        }

        else if (exercises.Count < 7)
        {
            Console.WriteLine("Beginner");
        }

        else if (exercises.Count > 8)
        {
            Console.WriteLine("Active");
        }
    }

    static void AddCycling(List<Exercise> exercises)
    {
        Console.Write("Date: ");
        string date = Console.ReadLine();

        Console.Write("Duration (minutes): ");
        int duration = int.Parse(Console.ReadLine());

        Console.Write("Distance (miles): ");
        double distance = double.Parse(Console.ReadLine());

        exercises.Add(new Cycling(date, duration, distance));

        Console.WriteLine("Cycling workout added.");
        Pause();
    }

    static void AddRunning(List<Exercise> exercises)
    {
        Console.Write("Date: ");
        string date = Console.ReadLine();

        Console.Write("Duration (minutes): ");
        int duration = int.Parse(Console.ReadLine());

        Console.Write("Distance (miles): ");
        double distance = double.Parse(Console.ReadLine());

        exercises.Add(new Running(date, duration, distance));

        Console.WriteLine("Running workout added.");
        Pause();
    }

    static void AddStrength(List<Exercise> exercises)
    {
        Console.Write("Date: ");
        string date = Console.ReadLine();

        Console.Write("Duration (minutes): ");
        int duration = int.Parse(Console.ReadLine());

        Console.Write("Weight: ");
        int weight = int.Parse(Console.ReadLine());

        Console.Write("Repetitions: ");
        int reps = int.Parse(Console.ReadLine());

        exercises.Add(new StrengthTraining(date, duration, weight, reps));

        Console.WriteLine("Strength Training workout added.");
        Pause();
    }

    static void AddSwimming(List<Exercise> exercises)
    {
        Console.Write("Date: ");
        string date = Console.ReadLine();

        Console.Write("Duration (minutes): ");
        int duration = int.Parse(Console.ReadLine());

        Console.Write("Number of laps: ");
        int laps = int.Parse(Console.ReadLine());

        exercises.Add(new Swimming(date, duration, laps));

        Console.WriteLine("Swimming workout added.");
    }

    static void DisplayExercises(List<Exercise> exercises)
    {
        Console.WriteLine("\nWorkout History");

        foreach (Exercise exercise in exercises)
        {
            Console.WriteLine(exercise.GetSummary());
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nPress enter to continue.");
        Console.ReadLine();
    }

}