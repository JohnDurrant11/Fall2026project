using System;

class Menu
{
    Goal _displayGoals = new SimpleGoal();
    SimpleGoal _simpleGoal = new SimpleGoal();
    ChecklistGoal _checkGoal = new ChecklistGoal();
    EternalGoal _eternalGoal = new EternalGoal();
    private bool _continue = true;
    public void RunMenu()
    {
        _displayGoals.LoadGoals("GoalsList.csv");
        while (_continue == true)
        {
            _displayGoals.DisplayPoints();
            MenuChosen(MenuOptions());
        }
    }

    private int MenuOptions()
    {
        Console.WriteLine("1. Create new goal");
        Console.WriteLine("2. Display goals");
        Console.WriteLine("3. Save goal");
        Console.WriteLine("4. Load goals");
        Console.WriteLine("5. Record event");
        Console.WriteLine("0. Quit program");
        int userInput = CheckUserChoice();

        return userInput;
    }
    private void MenuChosen(int userChoice)
    {
        if (userChoice == 1)
        {
            CreateGoal(NewGoalType());
        }
        else if (userChoice == 2)
        {
            _displayGoals.DisplayGoals();
            Console.ReadLine();
        }
        else if (userChoice == 3)
        {
            Console.Clear();
            Console.WriteLine("Goals saved successfully.");
            _displayGoals.SaveGoals("GoalsList.csv");
            Console.ReadLine();
        }
        else if (userChoice == 4)
        {
            Console.Clear();
            Console.WriteLine("Goals loadeded successfully.");
            _displayGoals.LoadGoals("GoalsList.csv");
            Console.ReadLine();
        }
        else if (userChoice == 5)
        {
            _displayGoals.DisplayGoals();
            Console.WriteLine("Which goal did you accomplish?");
            int userInput = CheckUserChoice();
            int index = userInput - 1;
            string type = _displayGoals.GetGoalType(userInput);

            if (type == "Simple")
            {
                _simpleGoal.RecordEvent(index);
            }
            else if (type == "Eternal")
            {
                _eternalGoal.RecordEvent(index);
            }
            else if (type == "Checklist")
            {
                _checkGoal.RecordEvent(index);
            }
            else
            {
                _continue = true;
                Console.WriteLine("Invalid goal number.");
            }
            Console.ReadLine();
        }
    }
    private int NewGoalType()
    {
        Console.Clear();
        Console.WriteLine("What kind of goal would you like to create today?");
        Console.WriteLine("1. Basic");
        Console.WriteLine("2. Checklist");
        Console.WriteLine("3. Eternal");
        int userInput = CheckUserChoice();

        return userInput;
    }

    private void CreateGoal(int userChoice)
    {
        Console.Clear();
        if (userChoice == 1)
        {
            _simpleGoal.RunSimpleGoal();
        }
        else if (userChoice == 2)
        {
            _checkGoal.RunChecklistGoal();
        }
        else if (userChoice == 3)
        {
            _eternalGoal.RunEternalGoal();
        }
    }

    private int CheckUserChoice()
    {
        Console.Write("Select a choice: ");
        string _userChoice = Console.ReadLine();
        if (int.TryParse(_userChoice, out int _menuChoice))
        {
            if (_menuChoice == 0)
        {
            _continue = false;
        }
           return _menuChoice; 
        }
        return -1;
    }
}