using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayGoals()
    {
        Console.WriteLine("Your Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordEvent(int index)
    {
        Goal goal = _goals[index];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already completed!");
            return;
        }

        goal.RecordEvent();
        _score += goal.Points;

        if (goal.IsComplete() && goal is ChecklistGoal checklistGoal)
        {
            _score += checklistGoal.Bonus;

            Console.WriteLine($"Congratulations! You earned {checklistGoal.Bonus} bonus points!");
        }
    }

    public void DisplayScore()
    {
        Console.WriteLine($"Your current score is: {_score}");
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
    }

    public void LoadGoals(string filename)
    {
        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            Console.WriteLine("The save file is empty.");
            return;
        }

        _score = int.Parse(lines[0]);

        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(':');

            string goalType = parts[0];
            string[] details = parts[1].Split(',');

            if (goalType == "SimpleGoal")
            {
                string shortName = details[0];
                string description = details[1];
                int points = int.Parse(details[2]);
                bool isComplete = bool.Parse(details[3]);

                SimpleGoal goal = new SimpleGoal(shortName, description, points);

                if (isComplete)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }

            else if (goalType == "EternalGoal")
            {
                string shortName = details[0];
                string description = details[1];
                int points = int.Parse(details[2]);

                EternalGoal goal = new EternalGoal(shortName, description, points);

                _goals.Add(goal);
            }

            else if (goalType == "ChecklistGoal")
            {
                string shortName = details[0];
                string description = details[1];
                int points = int.Parse(details[2]);
                int amountCompleted = int.Parse(details[3]);
                int target = int.Parse(details[4]);
                int bonus = int.Parse(details[5]);

                ChecklistGoal goal = new ChecklistGoal(
                    shortName,
                    description,
                    points,
                    target,
                    bonus
                );

                for (int j = 0; j < amountCompleted; j++)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
        }
    }
}