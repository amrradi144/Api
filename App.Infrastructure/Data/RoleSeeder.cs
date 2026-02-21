using Microsoft.AspNetCore.Identity;
using System.Diagnostics.Metrics;

namespace App.Infrastructure.Data
{
    public class RoleSeeder
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role)) 
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
