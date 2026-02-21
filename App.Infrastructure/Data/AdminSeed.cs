using App.Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace App.Infrastructure.Data
{
    public class AdminSeed
    {
        public static async Task SeedAsync(UserManager<AppUser> userManger)
        {
            var adminEmail = "admin@gmail.com";
            var adminPassword = "Admin@123";
            var existingAdmin = await userManger.FindByEmailAsync(adminEmail);

            if (existingAdmin != null)
                return;
            var adminUser = new AppUser
            {
                Email = adminEmail,
                UserName = "admin"
            };
            var result = await userManger.CreateAsync(adminUser,adminPassword);

            if (result.Succeeded)
                await userManger.AddToRoleAsync(adminUser, "Admin");
        }
    }
}
