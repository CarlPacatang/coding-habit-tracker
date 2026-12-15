using System;
using System.Security.Cryptography;
using MySql.Data.MySqlClient;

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

// Handles user login, registration, and salted PBKDF2 password hashing
public class AuthService
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    private readonly string _connectionString;

    public AuthService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Fetches the user by username, then verifies the salted PBKDF2 hash in C#
    public AuthenticatedSession? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Please enter both username and password.");

        string cleanUsername = username.Trim();

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        const string sql = "SELECT id, username, password_hash FROM users WHERE username = @username LIMIT 1;";
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@username", cleanUsername);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        string storedHash = reader.GetString("password_hash");
        if (!VerifyPassword(password, storedHash))
            return null;

        int userId = reader.GetInt32("id");
        string dbUsername = reader.GetString("username");
        return new AuthenticatedSession(userId, dbUsername, dbUsername);
    }

    // Registers a new user with a randomly salted PBKDF2 password hash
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

        string saltedHash = HashPassword(password);
        const string insertSql = @"
            INSERT INTO users (username, password_hash) VALUES (@username, @passwordHash);
            SELECT LAST_INSERT_ID();";

        using var insertCommand = new MySqlCommand(insertSql, connection);
        insertCommand.Parameters.AddWithValue("@username", cleanUsername);
        insertCommand.Parameters.AddWithValue("@passwordHash", saltedHash);

        int createdUserId = Convert.ToInt32(insertCommand.ExecuteScalar());
        return new AuthenticatedSession(createdUserId, displayName, cleanUsername);
    }

    private static string HashPassword(string plainPassword)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(plainPassword, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string plainPassword, string storedHash)
    {
        string[] parts = storedHash.Split(':');
        if (parts.Length != 2)
            return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expectedHash = Convert.FromBase64String(parts[1]);
        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(plainPassword, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}