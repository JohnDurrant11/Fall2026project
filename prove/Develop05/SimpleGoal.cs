using System;

class SimpleGoal : Goal
{
    public void RunSimpleGoal()
    {
        FormatGoal("Simple");
    }

    public override void RecordEvent(int index)
    {
        if (_completionStatus[index] != "[X]")
        {
            _completionStatus[index] = "[X]";
            _totalPoints += _pointValue[index];
            Console.WriteLine($"Congragulations! You earned {_pointValue[index]} points!");
        }
        else
        {
            Console.WriteLine("This goal is already completed.");
        }
    }
}