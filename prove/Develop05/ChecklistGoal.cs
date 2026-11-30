using System;

class ChecklistGoal : Goal
{
    public void RunChecklistGoal()
    {
        FormatGoal("Checklist");
        ChecklistQuestions();
    }

    private void ChecklistQuestions()
    {
        Console.WriteLine("How many times to complete this goal? ");
        string  _targetInput = Console.ReadLine();

        Console.WriteLine("What is the bonus for accomplishing it that many times? ");
        int _bonusInput = int.Parse(Console.ReadLine());

        int lastIndex = _checklistProgress.Count - 1;
        _checklistProgress[lastIndex] = $" -- Currently completed: 0/{_targetInput}";
        _bonusPoints[lastIndex] = _bonusInput;
    }

    public override void RecordEvent(int index)
    {
        if (_completionStatus[index] == "[X]")
        {
            Console.WriteLine("This checklist goal is already completed.");
            return;
        }

        string progressText = _checklistProgress[index].Replace(" -- Currently completed: ", "");
        string[] counts = progressText.Split('/');
        int current = int.Parse(counts[0]);
        int target = int.Parse(counts[1]);

        current ++;
        _checklistProgress[index] = $" -- Currently completed: {current}/{target}";
        _totalPoints += _pointValue[index];
        Console.WriteLine($"Congratulations! You earned {_pointValue[index]} points!");

        if (current >= target)
        {
            _completionStatus[index] = "[X]";
            _totalPoints += _bonusPoints[index];
            Console.WriteLine("You completed the checklist goal!");
        }
    }

}