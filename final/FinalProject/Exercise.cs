using System;

public abstract class Exercise
{
    protected string _date;
    protected int _duration;

    public Exercise(string date, int duration)
    {
        _date = date;
        _duration = duration;
    }

    public string GetDate()
    {
        return _date;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public string GetSummary()
    {
        return $"{_date} - {GetType().Name} - {_duration} min";
    }
}