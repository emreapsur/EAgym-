using System.ComponentModel.DataAnnotations;

namespace EAGymMvcFrontend.Models;

public class AdminLoginViewModel
{
    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta gir.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli.")]
    public string Password { get; set; } = "";
}
