using System.Collections.Concurrent;
using youzone.Models;

namespace youzone.Services;

public class UserService
{
    private readonly ConcurrentDictionary<string, UserAccount> _users = new(StringComparer.OrdinalIgnoreCase);
    private int _idCounter = 1;

    public UserService()
    {
        // Seed a demo user
        Register("Collector Demo", "collector@example.com", "password123");
    }

    public (bool Success, string? Error, UserAccount? User) Register(string fullName, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return (false, "Name is required.", null);

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return (false, "Valid email is required.", null);

        if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            return (false, "Password must be at least 4 characters.", null);

        var trimmedEmail = email.Trim().ToLowerInvariant();

        if (_users.ContainsKey(trimmedEmail))
            return (false, "An account with this email already exists.", null);

        var user = new UserAccount
        {
            Id = _idCounter++,
            FullName = fullName.Trim(),
            Email = trimmedEmail,
            Password = password
        };

        _users[trimmedEmail] = user;
        return (true, null, user);
    }

    public (bool Success, string? Error, UserAccount? User) Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "Email and password are required.", null);

        var trimmedEmail = email.Trim().ToLowerInvariant();

        if (!_users.TryGetValue(trimmedEmail, out var user) || user.Password != password)
        {
            return (false, "Invalid email or password.", null);
        }

        return (true, null, user);
    }

    public UserAccount? GetByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        _users.TryGetValue(email.Trim().ToLowerInvariant(), out var user);
        return user;
    }
}
