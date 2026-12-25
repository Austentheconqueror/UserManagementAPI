using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public sealed class UserRequest
{
    private string name = "";
    private string email = "";

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must contain 2 to 80 characters.")]
    public string Name
    {
        get => name;
        set => name = value?.Trim() ?? "";
    }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(120)]
    public string Email
    {
        get => email;
        set => email = value?.Trim() ?? "";
    }
}
