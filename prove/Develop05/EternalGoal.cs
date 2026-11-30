using System;

class EternalGoal : Goal
{
    public void RunEternalGoal()
    {
        FormatGoal("Eternal");
    }

    public override void RecordEvent(int index)
    {
        _totalPoints += _pointValue[index];
        Console.WriteLine($"Congradulations! You earned {_pointValue[index]} points!");
    }
}