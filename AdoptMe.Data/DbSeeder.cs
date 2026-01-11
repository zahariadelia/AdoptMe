using Microsoft.AspNetCore.Identity;
using AdoptMe.Data.Models;
using Microsoft.Extensions.DependencyInjection;

namespace AdoptMe.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AdoptMeContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            context.Database.EnsureCreated();

            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@adoptme.ro";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await userManager.CreateAsync(adminUser, "Parola123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            if (!context.Shelters.Any())
            {
                var shelters = new List<Shelter>
                {
                    new Shelter { Name = "Adăpost Cluj", Address = "Str. Animăluțelor 12", ContactInfo = "0740123456" },
                    new Shelter { Name = "Casa Pisicilor", Address = "Str. Motanilor 5", ContactInfo = "0755987321" },
                    new Shelter { Name = "Refugiul Verde", Address = "Str. Pădurii 88", ContactInfo = "0766333444" },
                    new Shelter { Name = "Adăpostul Speranței", Address = "Str. Libertății 101", ContactInfo = "0722111222" },
                    new Shelter { Name = "Căsuța Cățelușilor", Address = "Bd. Zorilor 33", ContactInfo = "0733456789" }
                };

                context.Shelters.AddRange(shelters);
                await context.SaveChangesAsync();
            }
        }
    }
}