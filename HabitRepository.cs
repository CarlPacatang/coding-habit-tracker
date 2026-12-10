using System.Collections.Generic;
using MySql.Data.MySqlClient;

// Handles all SQL queries for reading and modifying the habits table
public class HabitRepository
{
    private readonly string _connectionString;

    public HabitRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Fetches all habit records from MySQL ordered from newest to oldest ID
    public List<CodingHabit> FetchAll()
    {
        var habitList = new List<CodingHabit>();
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "SELECT id, habit_date, habit_name, status FROM habits ORDER BY id DESC;";
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            habitList.Add(new CodingHabit(
                reader.GetInt32("id"),
                reader.GetString("habit_date"),
                reader.GetString("habit_name"),
                reader.GetString("status")
            ));
        }

        return habitList;
    }

    // Inserts a new habit log into the habits table
    public void Insert(CodingHabit habitRecord)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "INSERT INTO habits (habit_date, habit_name, status) VALUES (@date, @name, @status);";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@date", habitRecord.HabitDate);
        command.Parameters.AddWithValue("@name", habitRecord.HabitName);
        command.Parameters.AddWithValue("@status", habitRecord.Status);
        command.ExecuteNonQuery();
    }

    // Updates an existing habit's name and status by ID in MySQL
    public void Update(int habitId, string habitName, string status)
    {
        string cleanName = CodingHabit.ValidateHabitName(habitName);

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "UPDATE habits SET habit_name = @name, status = @status WHERE id = @id;";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", cleanName);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@id", habitId);
        command.ExecuteNonQuery();
    }

    // Deletes a habit log from MySQL by ID
    public void Delete(int habitId)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "DELETE FROM habits WHERE id = @id;";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", habitId);
        command.ExecuteNonQuery();
    }
}