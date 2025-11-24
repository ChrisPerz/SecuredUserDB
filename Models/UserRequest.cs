using System.ComponentModel.DataAnnotations;

namespace Models;
public class UserRequest
{
    [Required(ErrorMessage = "Username is required")]
    public string? Username { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string? Email { get; set; }
}
