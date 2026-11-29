using CatalogModel.Models;
using CatalogModel.Models.AccountModels;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CatalogService
{
    public class DatabaseInitialiser
    {
        public static async Task SeedDataAsync(UserManager<ApplicationModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            if(userManager ==null && roleManager == null)
            {
                Console.WriteLine("UserManager and RoleManager are null. Cannot seed data.");
                return;
            }

            var adminexists = await roleManager.RoleExistsAsync("Admin");

            if (!adminexists)
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var userexists = await roleManager.RoleExistsAsync("User");
            if(!userexists)
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            var result = await userManager.FindByNameAsync("admin@bushrafarheena.com");

            if (result == null)
            {
                ApplicationModel user = new ApplicationModel()
                {

                    FullName = "Adminstrator",
                    Email = "admin@bushrafarheena.com",
                    UserName = "admin@bushrafarheena.com",
                    PhoneNumber = "7671066919",
                    Address = "Kavali",
                };

                var registerUser = await userManager.CreateAsync(user, "Bushra@123");

                if (registerUser != null)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }


        }
    }
}
