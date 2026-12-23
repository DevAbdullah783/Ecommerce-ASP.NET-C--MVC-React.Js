using System.ComponentModel.DataAnnotations;

namespace WebApplicationOne.Models;

public sealed class ForgotPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Message { get; set; }
}
