using System.ComponentModel.DataAnnotations;

namespace MovieBox.Models.Account;

public class LoginViewModel
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Emaili është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Emaili nuk është i vlefshëm.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Fjalëkalimi")]
    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Më mbaj të kyçur")]
    public bool RememberMe { get; set; }
}
