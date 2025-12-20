using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }

    public LoginRole Role { get; set; } = LoginRole.Member;
}
