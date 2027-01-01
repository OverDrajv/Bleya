using System.ComponentModel.DataAnnotations;

namespace Identity.DTOs;

public class RegisterDTO
{
    [Required(ErrorMessage = "FirstName is required")]
    
    [StringLength(100)]
    public string FirstName { get; set; }
    [Required(ErrorMessage = "LastName is required")]
    [StringLength(100)]
    public string LastName { get; set; }
    [Required(ErrorMessage = "Username is required")]
    [StringLength(100, ErrorMessage = "Username cannot exceed 100 characters.")]
    public string Username { get; set; }
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }
}