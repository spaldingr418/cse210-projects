using System;

public class Lifestyle : Goal
{
    public Lifestyle(string task) : base(task, 5, false)
    {
        
    }

    public Lifestyle(string task, bool completed) : base(task, 5, completed)
    {
        
    }
    
    public override string GetCategory()
    {
        return "Lifestyle";
    }

    public override string GetStringRepresentation()
    {
        return $"Lifestyle|{_task}|{_completed}";
    }
}