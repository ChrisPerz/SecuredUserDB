
using Models;

public interface IUserService
{
    Task<(bool Success, string Message)> RegisterUserAsync(UserRequest request);

    /// <summary>
    /// Retrieves a user by email using a parameterized query (safe against SQL injection).
    /// </summary>
    Task<User?> GetUserByEmailAsync(string email);
}