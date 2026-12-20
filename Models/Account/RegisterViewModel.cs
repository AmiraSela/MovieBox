using System.ComponentModel.DataAnnotations;

namespace MovieBox.Models.Account;

public class RegisterViewModel
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Emaili është i detyrueshëm.")]
    [EmailAddress(ErrorMessage = "Emaili nuk është i vlefshëm.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Fjalëkalimi")]
    [Required(ErrorMessage = "Fjalëkalimi është i detyrueshëm.")]
    [MinLength(12, ErrorMessage = "Fjalëkalimi duhet të ketë të paktën 12 karaktere.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Konfirmo fjalëkalimin")]
    [Required(ErrorMessage = "Konfirmimi i fjalëkalimit është i detyrueshëm.")]
    [Compare(nameof(Password), ErrorMessage = "Fjalëkalimet nuk përputhen.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}
