using System; 

public class Spiritual : Goal
{

    public Spiritual(string task) : base(task, 5, false)
    {
        
    }
    
    public Spiritual(string task, bool completed) : base(task, 5, completed)
    {
        
    }
    public override string GetCategory()
    {
        return "Spiritual Health";
    }


    public override string GetStringRepresentation()
    {
        return $"Spiritual Health|{_task}|{_completed}";
    }
}