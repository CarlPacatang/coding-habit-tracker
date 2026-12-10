using System;

// Model class representing a single coding habit entry
public class CodingHabit
{
    private string _habitName = string.Empty;

    public int Id { get; set; }
    public string HabitDate { get; set; } = string.Empty;
    public string Status { get; set; } = "Completed";

    // Validates and trims the habit name whenever it is set
    public string HabitName
    {
        get => _habitName;
        set => _habitName = ValidateHabitName(value);
    }

    // Constructor used when loading an existing habit record from MySQL (includes Id)
    public CodingHabit(int id, string habitDate, string habitName, string status)
    {
        Id = id;
        HabitDate = habitDate;
        HabitName = habitName;
        Status = status;
    }

    // Constructor used when creating a new habit record before saving to MySQL
    public CodingHabit(string habitDate, string habitName, string status = "Completed")
    {
        HabitDate = habitDate;
        HabitName = habitName;
        Status = status;
    }

    // Shared validation rule so habit names are never blank or un-trimmed
    public static string ValidateHabitName(string rawHabitName)
    {
        if (string.IsNullOrWhiteSpace(rawHabitName))
            throw new ArgumentException("Habit name cannot be empty.");

        return rawHabitName.Trim();
    }

    public override string ToString() => $"{HabitDate} - {HabitName} [{Status}]";
}