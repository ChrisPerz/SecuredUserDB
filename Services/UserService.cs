using Data;
using Models;
using Microsoft.EntityFrameworkCore;

namespace Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Success, string Message)> RegisterUserAsync(UserRequest request)
    {
        // Sanitize inputs (Required and EmailAddress validations are handled by ModelState)
        var sanitizedUsername = InputSanitizer.SanitizeUsername(request.Username);
        var sanitizedEmail = InputSanitizer.SanitizeEmail(request.Email);

        // Validate sanitized username
        if (string.IsNullOrWhiteSpace(sanitizedUsername))
        {
            return (false, "Username must contain at least 3 alphanumeric characters.");
        }

        // Check if email already exists
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == sanitizedEmail);
        if (existingUser != null)
        {
            return (false, "Email already registered.");
        }

        var user = new User
        {
            Username = sanitizedUsername,
            Email = sanitizedEmail
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return (true, "User registered successfully");
    }

    /// <summary>
    /// Retrieve a user by email using parameterized queries. Prefer LINQ (EF Core) which
    /// parameterizes automatically. An example of raw SQL with parameters is included
    /// commented below for demonstration.
    /// </summary>
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        // Normalize and sanitize the incoming value
        var sanitizedEmail = InputSanitizer.SanitizeEmail(email);

        // Recommended: use LINQ with EF Core (parameterized under the hood)
        // var user = await _context.Users
        //     .AsNoTracking()
        //     .FirstOrDefaultAsync(u => u.Email == sanitizedEmail);

        // if (user != null)
        //     return user;

        // Alternative: raw SQL using FromSqlInterpolated (parameterized safely)
        var found = await _context.Users
            .FromSqlInterpolated($"SELECT * FROM Users WHERE Email = {sanitizedEmail}")
            .AsNoTracking()
            .FirstOrDefaultAsync();
        return found;

        // return null;
    }
}