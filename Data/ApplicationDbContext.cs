using EAGymMvcFrontend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EAGymMvcFrontend.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Appointment> Appointments { get; set; } = default!;
    public DbSet<Service> Services { get; set; } = default!;
    public DbSet<TrainerAvailability> TrainerAvailabilities => Set<TrainerAvailability>();


}
