using Microsoft.AspNetCore.Identity;

namespace EAGymMvcFrontend.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? UserType { get; set; } // Admin | Member | Trainer
}
