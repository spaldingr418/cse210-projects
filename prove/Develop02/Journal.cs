using System;

public class Journal
{
    public List<JournalEntry> _entries = new List<JournalEntry>();
    public void AddEntry(JournalEntry entry)
    {
        _entries.Add(entry);
    }
    public void DisplayEntries()
    {
    foreach (JournalEntry entry in _entries)
    {
        Console.WriteLine($"Today's Date: {entry.Date}");
        Console.WriteLine($"{entry.Prompt}");
        Console.WriteLine($"Thoughts: {entry.Journal_Entry}");
        Console.WriteLine();
    }
    }
    public void SaveToFile(string fileName)
    {
        using (StreamWriter writer = new StreamWriter(fileName))
        {
            foreach (JournalEntry entry in _entries)
            {
                writer.WriteLine(entry.ToString());
            }
        }
        Console.WriteLine("Saved Journal Entry .");
    }
    public void LoadFromFile(string fileName)
    {
        _entries.Clear();
        string[] lines = File.ReadAllLines(fileName);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            JournalEntry entry = new JournalEntry
            {
                Date = parts[0],
                Prompt = parts[1],
                Journal_Entry = parts[2]
            };
            _entries.Add(entry);
        }
    }
}