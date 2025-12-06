using EmployeesManagement.Models;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace EmployeesManagement.Data
{
    public static class SeedUsers
    {
        public static async Task SeedUsersAndAssignRolesAsync(UserManager<ApplicationUser> userManager)
        {
            // 👤 Seed Default Admin
            string adminEmail = "admin@ems.com";
            string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

           
           
            string hrEmail = "hr@ems.com";
            var hrUser = await userManager.FindByEmailAsync(hrEmail);
            if (hrUser == null)
            {
                hrUser = new ApplicationUser
                {
                    UserName = hrEmail,
                    Email = hrEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(hrUser, "HR@123");
                if (result.Succeeded) 
                {
                    await userManager.AddToRoleAsync(hrUser, "HRManager");
                }
            }
            
        }
    }
}
