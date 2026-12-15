using System;
using System.Collections.Generic;
using System.Linq;

public class HabitSummary
{
    public int TotalLogs { get; set; }
    public int LoggedToday { get; set; }
    public int CompletedCount { get; set; }
    public int CompletionRate { get; set; }
}

// Computes dashboard KPIs and filtering logic outside of the UI form
public class HabitAnalyticsService
{
    public HabitSummary CalculateSummary(List<CodingHabit> habits)
    {
        string today = DateTime.Today.ToString("yyyy-MM-dd");
        int total = habits.Count;
        int todayCount = habits.Count(h => h.HabitDate == today);
        int completed = habits.Count(h => h.Status == "Completed");
        int rate = total == 0 ? 0 : (int)Math.Round(completed * 100.0 / total);

        return new HabitSummary
        {
            TotalLogs = total,
            LoggedToday = todayCount,
            CompletedCount = completed,
            CompletionRate = rate
        };
    }

    public List<CodingHabit> FilterHabits(List<CodingHabit> habits, string searchQuery, string statusFilter)
    {
        string query = (searchQuery ?? string.Empty).Trim().ToLowerInvariant();
        string status = string.IsNullOrEmpty(statusFilter) ? "All Statuses" : statusFilter;

        return habits.Where(item =>
        {
            bool matchesSearch = string.IsNullOrEmpty(query)
                || item.HabitName.ToLowerInvariant().Contains(query)
                || item.HabitDate.ToLowerInvariant().Contains(query);

            bool matchesStatus = status == "All Statuses" || item.Status == status;
            return matchesSearch && matchesStatus;
        }).ToList();
    }
}