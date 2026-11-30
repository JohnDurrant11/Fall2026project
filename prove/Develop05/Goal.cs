using System;
using System.Runtime.CompilerServices;

public abstract class Goal
{
    protected static List<string> _goalType = new List<string>();
    protected static List<string> _completionStatus = new List<string>();
    protected static List<string> _goalName = new List<string>();
    protected static List<string> _goalDescription = new List<string>();
    protected static List<int> _pointValue = new List<int>();
    protected static List<string> _checklistProgress = new List<string>();
    protected static List<int> _bonusPoints = new List<int>();
    protected static int _totalPoints = 0;
    
    protected void FormatGoal(string goalType)
    {
        GoalName();
        GoalDescription();
        GoalPointValue();

        _goalType.Add(goalType);
        _completionStatus.Add("[ ]");
        _checklistProgress.Add("");
        _bonusPoints.Add(0);
    }

    private void GoalName()
    {
        Console.WriteLine("What is the name of the goal?");
        Console.Write("~ ");
        string _input = Console.ReadLine();
        _goalName.Add(_input);
    }

    private void GoalDescription()
    {
        Console.WriteLine("What is a short description of it?");
        Console.Write("~ ");
        string _input = Console.ReadLine();
        _goalDescription.Add(_input);
    }

    private void GoalPointValue()
    {
        Console.WriteLine("What is the amount of points associated with this?");
        Console.Write("~ ");
        string _input = Console.ReadLine();
        if (int.TryParse(_input, out int _intInput))
        {
           _pointValue.Add(_intInput); 
        }
    }
    public void DisplayGoals()
    {
        for (int i = 0; i < _goalName.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_completionStatus[i]} {_goalName[i]} ({_goalDescription[i]}) - {_pointValue[i]} points. {_checklistProgress[i]}");
        }
    }

    public void DisplayPoints()
    {
        Console.Clear();
        Console.WriteLine($"You have {_totalPoints} points.");
        Console.WriteLine();
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            for (int i = 0; i < _goalName.Count; i++)
            {
                outputFile.WriteLine($"{_goalType[i]}~{_completionStatus[i]}~{_goalName[i]}~{_goalDescription[i]}~{_pointValue[i]}~{_checklistProgress[i]}~{_bonusPoints[i]}");
            }
        }
    }

    public void LoadGoals(string filename)
    {
        _goalType.Clear();
        _goalName.Clear();
        _goalDescription.Clear();
        _pointValue.Clear();
        _completionStatus.Clear();
        _checklistProgress.Clear();
        _bonusPoints.Clear();

        string[] lines = System.IO.File.ReadAllLines(filename);
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            string[] parts = line.Split("~");
            _goalType.Add(parts[0]);
            _completionStatus.Add(parts[1]);
            _goalName.Add(parts[2]);
            _goalDescription.Add(parts[3]);
            _pointValue.Add(int.Parse(parts[4]));
            _checklistProgress.Add(parts[5]);
            _bonusPoints.Add(int.Parse(parts[6]));
        }
    }

    public string GetGoalType(int userInput)
    {
        int index = userInput - 1;
        if (index >= 0 && index < _goalType.Count)
        {
            return _goalType[index];
        }
        return "";
    }

    public abstract void RecordEvent(int index);
}