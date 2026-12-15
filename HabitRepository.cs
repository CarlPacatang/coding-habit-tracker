using System.Collections.Generic;
using MySql.Data.MySqlClient;

// Handles all MySQL CRUD queries for the habits table, isolated by user_id
public class HabitRepository : IHabitRepository
{
    private readonly string _connectionString;

    public HabitRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Fetches only the logged-in user's habits, newest first
    public List<CodingHabit> FetchAll(int userId)
    {
        var habitList = new List<CodingHabit>();
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = @"
            SELECT id, user_id, habit_date, habit_name, status
            FROM habits
            WHERE user_id = @userId
            ORDER BY id DESC;";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userId", userId);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            habitList.Add(new CodingHabit(
                reader.GetInt32("id"),
                reader.GetInt32("user_id"),
                reader.GetString("habit_date"),
                reader.GetString("habit_name"),
                reader.GetString("status")
            ));
        }

        return habitList;
    }

    // Inserts a new habit linked to the logged-in user
    public void Insert(CodingHabit habitRecord)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = @"
            INSERT INTO habits (user_id, habit_date, habit_name, status)
            VALUES (@userId, @date, @name, @status);";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userId", habitRecord.UserId);
        command.Parameters.AddWithValue("@date", habitRecord.HabitDate);
        command.Parameters.AddWithValue("@name", habitRecord.HabitName);
        command.Parameters.AddWithValue("@status", habitRecord.Status);
        command.ExecuteNonQuery();
    }

    // Updates a habit only if it belongs to the logged-in user
    public void Update(int habitId, int userId, string habitName, string status)
    {
        string cleanName = CodingHabit.ValidateHabitName(habitName);

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = @"
            UPDATE habits
            SET habit_name = @name, status = @status
            WHERE id = @id AND user_id = @userId;";

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", cleanName);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@id", habitId);
        command.Parameters.AddWithValue("@userId", userId);
        command.ExecuteNonQuery();
    }

    // Deletes a habit only if it belongs to the logged-in user
    public void Delete(int habitId, int userId)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "DELETE FROM habits WHERE id = @id AND user_id = @userId;";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", habitId);
        command.Parameters.AddWithValue("@userId", userId);
        command.ExecuteNonQuery();
    }
}