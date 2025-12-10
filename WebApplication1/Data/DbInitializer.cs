using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var pending = await context.Database.GetPendingMigrationsAsync();
        if (pending.Any())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        const string adminRole = "Admin";
        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            await roleManager.CreateAsync(new IdentityRole(adminRole));
        }

        var adminEmail = configuration["Admin:Email"] ?? "admin@ranking.local";
        var adminPassword = configuration["Admin:Password"] ?? "ChangeThisPassword123!";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            await userManager.CreateAsync(adminUser, adminPassword);
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }
        else if (!await userManager.IsInRoleAsync(adminUser, adminRole))
        {
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }

        if (!await context.Rankings.AnyAsync())
        {
            var seedData = new[]
            {
                new RankingEntry { Name = "Campus A", Category = "School", Region = "NA", Tier = "S", Score = 1850, Mode = "Academics", Notes = "STEM focus" },
                new RankingEntry { Name = "Server Prime", Category = "Server", Region = "EU", Tier = "A", Score = 1725, Mode = "UHC", Notes = "Competitive events" },
                new RankingEntry { Name = "Arena Hub", Category = "Server", Region = "APAC", Tier = "B", Score = 1490, Mode = "Sword", Notes = "Good ping in APAC" }
            };
            context.Rankings.AddRange(seedData);
            await context.SaveChangesAsync();
        }
    }
}

