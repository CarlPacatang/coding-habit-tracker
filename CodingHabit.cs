using System;

// Concrete model representing a user's coding habit log
public class CodingHabit : TrackableActivity
{
    private string _habitName = string.Empty;

    public string HabitDate
    {
        get => ActivityDate;
        set => ActivityDate = value;
    }

    public string HabitName
    {
        get => _habitName;
        set => _habitName = ValidateHabitName(value);
    }

    // Constructor used when loading an existing habit from MySQL
    public CodingHabit(int id, int userId, string habitDate, string habitName, string status)
        : base(id, userId, habitDate, status)
    {
        HabitName = habitName;
    }

    // Constructor used when creating a new habit before saving to MySQL
    public CodingHabit(int userId, string habitDate, string habitName, string status = "Completed")
        : base(0, userId, habitDate, status)
    {
        HabitName = habitName;
    }

    public static string ValidateHabitName(string rawHabitName)
    {
        if (string.IsNullOrWhiteSpace(rawHabitName))
            throw new ArgumentException("Habit name cannot be empty.");

        return rawHabitName.Trim();
    }

    public override string GetSummary() => $"{HabitDate} - {HabitName} [{Status}]";
    public override string ToString() => GetSummary();
}