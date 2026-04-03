using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using projet_dotnet.Models;

namespace projet_dotnet.Database
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = services.GetRequiredService<IConfiguration>();

            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminEmail = configuration["AdminSettings:AdminEmail"] ?? "admin@train.com";
            string adminPassword = configuration["AdminSettings:AdminPassword"] ?? "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }

        // =========================
        // TRAIN SEEDER
        // =========================
        public static async Task SeedTrainsAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();

            // Prevent duplicate seeding
            if (await context.Trains.AnyAsync())
                return;

            var trains = new List<Train>();

            // 20 Kenitra -> Casa Port
            for (int i = 1; i <= 20; i++)
            {
                trains.Add(new Train
                {
                    TrainNumber = $"KCP-{i:D3}",
                    DepartureCity = "Kenitra",
                    ArrivalCity = "Casa Port"
                });
            }

            // 20 Casa Port -> Kenitra
            for (int i = 1; i <= 20; i++)
            {
                trains.Add(new Train
                {
                    TrainNumber = $"CPK-{i:D3}",
                    DepartureCity = "Casa Port",
                    ArrivalCity = "Kenitra"
                });
            }

            // 20 Fes -> Marrakech
            for (int i = 1; i <= 20; i++)
            {
                trains.Add(new Train
                {
                    TrainNumber = $"FM-{i:D3}",
                    DepartureCity = "Fes",
                    ArrivalCity = "Marrakech"
                });
            }

            // 20 Marrakech -> Fes
            for (int i = 1; i <= 20; i++)
            {
                trains.Add(new Train
                {
                    TrainNumber = $"MF-{i:D3}",
                    DepartureCity = "Marrakech",
                    ArrivalCity = "Fes"
                });
            }

            // 20 TGV Casa -> Tangier
            for (int i = 1; i <= 20; i++)
            {
                trains.Add(new Train
                {
                    TrainNumber = $"TGV-CT-{i:D3}",
                    DepartureCity = "Casa",
                    ArrivalCity = "Tangier"
                });
            }

            // 20 TGV Tangier -> Casa
            for (int i = 1; i <= 20; i++)
            {
                trains.Add(new Train
                {
                    TrainNumber = $"TGV-TC-{i:D3}",
                    DepartureCity = "Tangier",
                    ArrivalCity = "Casa"
                });
            }

            context.Trains.AddRange(trains);
            await context.SaveChangesAsync();
        }
    }
}
