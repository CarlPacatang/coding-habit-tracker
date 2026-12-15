using System;

// Abstract base class for any trackable activity logged by a user
public abstract class TrackableActivity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ActivityDate { get; set; } = string.Empty;
    public string Status { get; set; } = "Completed";

    protected TrackableActivity(int id, int userId, string activityDate, string status)
    {
        Id = id;
        UserId = userId;
        ActivityDate = activityDate;
        Status = status;
    }

    // Subclasses must provide a readable summary of the activity
    public abstract string GetSummary();
}