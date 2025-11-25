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
        if (!ModelState.IsValid)
            return View("UserForm", request);

        var result = await _userService.RegisterUserAsync(request);
        if (result.Success) return RedirectToAction("Success");
        ModelState.AddModelError(string.Empty, result.Message);
        return View("UserForm", request);
    }
}