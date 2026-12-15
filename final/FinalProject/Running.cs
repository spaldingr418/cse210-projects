using System;

public class Running : Exercise
{
    private double _distance;

    public Running(string date, int duration, double distance) : base(date, duration)
    {
        _distance = distance;
    }
    
        public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return(_distance / _duration) * 60;
    }

    public override double GetPace()
    {
        return _duration / _distance;
    }

    public new string GetSummary()
    {
        return $"{_date} Running ({_duration} min) - Distance: {GetDistance():F2} miles, Speed: {GetSpeed():F2} mph, Pace: {GetPace():F2} min per mile";
    }
}