using EAGymMvcFrontend.Data;
using EAGymMvcFrontend.Models;
using EAGymMvcFrontend.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IAiRecommendationService, OpenAiRecommendationService>();

// DB (MySQL) - configure in appsettings.json
var cs = builder.Configuration.GetConnectionString("DefaultConnection")
         ?? "server=localhost;port=3306;database=eagymdb;user=root;password=;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Allow demo admin password "sau" (3 chars). You can tighten later.
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 3;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Seed: Roles + Admin + Services
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // DB migrate
    await db.Database.MigrateAsync();

    // Roles
    string[] roles = { "Admin", "Member", "Trainer" };
    foreach (var r in roles)
    {
        if (!await roleManager.RoleExistsAsync(r))
            await roleManager.CreateAsync(new IdentityRole(r));
    }

    // Admin user
    var adminEmail = "b241210302@sakarya.edu.tr";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = "Admin",
            UserType = "Admin"
        };

        var created = await userManager.CreateAsync(adminUser, "sau");
        if (created.Succeeded)
            await userManager.AddToRoleAsync(adminUser, "Admin");
    }
    else
    {
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // Services (demo baþlangýç verisi)
    if (!await db.Services.AnyAsync())
    {
        db.Services.AddRange(
            new Service { Name = "Fitness", DurationMinutes = 60, Price = 250 },
            new Service { Name = "Yoga", DurationMinutes = 50, Price = 220 }
        );

        await db.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
