
public interface IUserService
{
    Task<(bool Success, string Message)> RegisterUserAsync(Models.UserRequest request);
}