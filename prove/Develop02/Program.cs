using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Journal Program!");

        Journal journal = new Journal();
        Prompts promptGenerator = new Prompts();

        string option = "";

        while (option != "5")
        {
            Console.WriteLine("Please choose an option:");
            Console.WriteLine("#1. Write a new entry.");
            Console.WriteLine("#2 Display the journal.");
            Console.WriteLine("#3 Save the Journal.");
            Console.WriteLine("#4 Load the journal.");
            Console.WriteLine("#5 Quit.");

            option = Console.ReadLine();

            switch (option)
            {
                case "1":
                string prompt = promptGenerator.GetRandomPrompt();
                Console.WriteLine(prompt);
                string response = Console.ReadLine();
                JournalEntry entry = new JournalEntry
                {
                    Date = DateTime.Now.ToShortDateString(),
                    Prompt = prompt,
                    Journal_Entry = response
                };
                journal.AddEntry(entry);
                break;

                case "2":
                journal.DisplayEntries();
                break;

                case "3":
                Console.Write("Please enter the filename: ");
                string fileName = Console.ReadLine();
                journal.SaveToFile(fileName);
                break;

                case "4":
                Console.Write("Please enter the filename: ");
                string loadFile = Console.ReadLine();
                journal.LoadFromFile(loadFile);
                break;

            }
        }
    }
}