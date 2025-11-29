using LearningSystem.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace LearningSystem.Models
{
    public class AppDbInitializer
    {
        //the method 
        public static async Task SeedRoles(IApplicationBuilder application)
        {
            using (var serviceScope = application.ApplicationServices.CreateAsyncScope())
            {
                var roleManager = serviceScope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                if (!await roleManager.RoleExistsAsync(UserRolesVM.Admin))
                    await roleManager.CreateAsync(new IdentityRole(UserRolesVM.Admin));
                if (!await roleManager.RoleExistsAsync(UserRolesVM.Student))
                    await roleManager.CreateAsync(new IdentityRole(UserRolesVM.Student));
             

            }
        }


    }
}
