using System;

public class StrengthTraining : Exercise
{
    private int _weight;
    private int _reps;

    public StrengthTraining(string date, int duration, int weight, int reps) : base(date, duration)
    {
        _weight = weight;
        _reps = reps;
    }

    public int GetScore()
    {
        return _duration * 6;
    }

    public int GetVolume()
    {
        return _weight * _reps;
    }

    public override double GetDistance()
    {
        return 0;
    }

    public override double GetSpeed()
    {
        return 0;
    }

    public override double GetPace()
    {
        return 0;
    }

    public new string GetSummary()
    {
        return $"{_date} Strength Training ({_duration} min) - Weight: {_weight} lbs, Reps: {_reps}, Volume: {GetVolume()}, Fitness Score: {GetScore()}";
    }
}