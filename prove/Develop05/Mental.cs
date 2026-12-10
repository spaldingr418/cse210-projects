using System;

public class Mental : Goal
{
    public Mental(string task) : base(task, 5, false)
    {
        
    }
    
    public Mental(string task, bool completed) : base(task, 5, completed)
    {
        
    }
    public override string GetCategory()
    {
        return "Mental Health";
    }

    public override string GetStringRepresentation()
    {
        return $"Mental Health|{_task}|{_completed}";
    }
}
