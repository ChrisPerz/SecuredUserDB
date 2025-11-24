using Microsoft.AspNetCore.Mvc;
using Models;

public class UserController : Controller
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("register")]
    public IActionResult Register()
    {
        return View("UserForm");
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromForm] UserRequest request)
    {
        var result = await _userService.RegisterUserAsync(request);
        if (result.Success)
        {
            return RedirectToAction("Success");
        }
        return View("UserForm", request);
    }
}