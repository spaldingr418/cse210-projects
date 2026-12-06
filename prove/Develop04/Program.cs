using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome! Please choose an activity.");

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Activity options:");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Refle1cting Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Quit");

            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Breathing breathing = new Breathing();
                    breathing.Run();
                    break;

                case "2":
                    Reflecting reflecting = new Reflecting();
                    reflecting.Run();
                    break;

                case "3":
                    Listing listing = new Listing();
                    listing.Run();
                    break;

                case "4":
                    running = false;
                    break;
            }

            Console.WriteLine("\nPlease press enter to continue.");
            Console.ReadLine();
        }

    } 
}