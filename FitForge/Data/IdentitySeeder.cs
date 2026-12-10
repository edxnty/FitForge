using Microsoft.AspNetCore.Identity;

namespace FitForge.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Admin", "Trainer", "Client" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // Demo accounts only. Give these to your tutor in your report.
        await CreateUser(userManager, "admin@fitforge.test", "Admin123!", "Admin User", "Admin");
        await CreateUser(userManager, "trainer@fitforge.test", "Trainer123!", "Trainer User", "Trainer");
        await CreateUser(userManager, "client@fitforge.test", "Client123!", "Client User", "Client");
    }

    private static async Task CreateUser(UserManager<ApplicationUser> um, string email, string password, string fullName, string role)
    {
        if (await um.FindByEmailAsync(email) != null) return;
        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, FullName = fullName };
        var result = await um.CreateAsync(user, password);
        if (result.Succeeded) await um.AddToRoleAsync(user, role);
    }
}
