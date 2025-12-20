using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models;

public class RegisterViewModel
{
    public LoginRole Role { get; set; } = LoginRole.Member;

    [Required(ErrorMessage = "Ad gerekli.")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Soyad gerekli.")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Şifre tekrar gerekli.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler aynı olmalı.")]
    public string Password2 { get; set; } = "";

    [Range(typeof(bool), "true", "true", ErrorMessage = "Şartları kabul etmelisin.")]
    public bool TermsAccepted { get; set; }
}
