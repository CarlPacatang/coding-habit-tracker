using System.Collections.Generic;

// Contract for habit data access, scoped strictly to a specific user
public interface IHabitRepository
{
    List<CodingHabit> FetchAll(int userId);
    void Insert(CodingHabit habitRecord);
    void Update(int habitId, int userId, string habitName, string status);
    void Delete(int habitId, int userId);
}