using System;

public abstract class Goal
{
    protected string _task;
    protected int _points;
    protected bool _completed;

    public Goal(string task, int points, bool completed)
    {
        _task = task;
        _points = points;
        _completed = completed;
    }

    public string GetName()
    {
        return _task;
    }

    public bool IsComplete()
    {
        return _completed;
    }

    public abstract string GetCategory();

    public virtual int RecordEvent()
    {
        if (!_completed)
        {
            _completed = true;
            Console.WriteLine("Task completed, keep up the great work!");
        
        return _points;
        }

        Console.WriteLine("This goal has already been completed.");
        return 0;
    }
    
    public string GetDetailsString()
    {
        string mark = _completed ? "X" : " ";
        return $"[{mark}] {_task} ({GetCategory()})";
    }

    public abstract string GetStringRepresentation();
}