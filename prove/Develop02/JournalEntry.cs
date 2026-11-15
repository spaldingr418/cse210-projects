using System;

public class JournalEntry
{
    public string Date {get; set; }
    public string Prompt {get; set;}

    public string Journal_Entry {get; set;}
    public override string ToString()
    {
        return $"{Date}|{Prompt}|{Journal_Entry}";
    }
}
