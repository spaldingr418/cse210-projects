using System;

public class Physical : Goal
{
    public Physical(string task) : base(task, 5, false)
    {
        
    }

    public Physical(string task, bool completed) : base(task, 5, completed)
    {
        
    }
    
    public override string GetCategory()
    {
        return "Physical Health";
    }

    public override string GetStringRepresentation()
    {
        return $"Physical Health|{_task}|{_completed}";
    }
}