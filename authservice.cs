using System;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

// Holds the signed-in user's details after login or registration succeeds
public class AuthenticatedSession
{
    public int UserId { get; set; }
    public string FullName { get; set; }
    public string Username { get; set; }

    public AuthenticatedSession(int userId, string fullName, string username)
    {
        UserId = userId;
        FullName = fullName;
        Username = username;
    }
}

// Handles user login, account registration, and password hashing in MySQL
public class AuthService
{
    private readonly string _connectionString;

    public AuthService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Checks if a matching username and hashed password exist and returns a session
    public AuthenticatedSession? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Please enter both username and password.");

        string cleanUsername = username.Trim();
        string hashedPassword = HashPassword(password);

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "SELECT id, username FROM users WHERE username = @username AND password_hash = @passwordHash LIMIT 1;";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@username", cleanUsername);
        command.Parameters.AddWithValue("@passwordHash", hashedPassword);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        int userId = reader.GetInt32("id");
        string dbUsername = reader.GetString("username");
        return new AuthenticatedSession(userId, dbUsername, dbUsername);
    }

    // Validates inputs, checks for duplicate usernames, saves a new user, and returns a session
    public AuthenticatedSession Register(string fullName, string username, string password)
    {
        string cleanUsername = username.Trim();
        string displayName = string.IsNullOrWhiteSpace(fullName) ? cleanUsername : fullName.Trim();

        if (cleanUsername.Length < 3)
            throw new ArgumentException("Username must be at least 3 characters.");
        if (password.Length < 4)
            throw new ArgumentException("Password must be at least 4 characters.");

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string checkSql = "SELECT COUNT(*) FROM users WHERE username = @username;";
        using var checkCommand = new MySqlCommand(checkSql, connection);
        checkCommand.Parameters.AddWithValue("@username", cleanUsername);
        if (Convert.ToInt64(checkCommand.ExecuteScalar()) > 0)
            throw new InvalidOperationException("That username already exists.");

        string hashedPassword = HashPassword(password);
        const string insertSql = @"
            INSERT INTO users (username, password_hash) VALUES (@username, @passwordHash);
            SELECT LAST_INSERT_ID();";

        using var insertCommand = new MySqlCommand(insertSql, connection);
        insertCommand.Parameters.AddWithValue("@username", cleanUsername);
        insertCommand.Parameters.AddWithValue("@passwordHash", hashedPassword);

        int createdUserId = Convert.ToInt32(insertCommand.ExecuteScalar());
        return new AuthenticatedSession(createdUserId, displayName, cleanUsername);
    }

    // Converts plain-text password into a SHA-256 hex string so raw passwords aren't stored
    private static string HashPassword(string plainPassword)
    {
        using var sha256 = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(plainPassword);
        byte[] hash = sha256.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}