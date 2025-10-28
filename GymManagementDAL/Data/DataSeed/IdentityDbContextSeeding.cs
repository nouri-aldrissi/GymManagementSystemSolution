using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementDAL.Data.DataSeed
{
    public static class IdentityDbContextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> roleManager ,UserManager<ApplicationUser> userManager )
        { 
            try
            {
                var HasUsets = userManager.Users.Any();
                var HasRoles = roleManager.Roles.Any();
                if (HasUsets && HasRoles) return false;

                if (!HasRoles)
                {
                    var Roles = new List<IdentityRole>()
                    {
                        new() {Name = "SuperAdimn"},
                        new() {Name = "Admin"}
                    };

                    foreach (var Role in Roles)
                    {
                        if (!roleManager.RoleExistsAsync(Role.Name!).Result)
                        {
                            roleManager.CreateAsync(Role).Wait();
                        }
 
                    }

                } 

                if (!HasUsets)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Mostafa",
                        LastName = "Hany",
                        UserName = "MostafaHany",
                        Email = "MostafaHany@gmail.com",
                        PhoneNumber = "01123456789",


                    };
                    userManager.CreateAsync(MainAdmin,"P@ssw0rd").Wait();

                    userManager.AddToRoleAsync(MainAdmin , "SuperAdimn").Wait();

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Ahmed",
                        LastName = "Omar",
                        UserName = "AhmedOmar",
                        Email = "AhmedOmar@gmail.com",
                        PhoneNumber = "01123456779",


                    };
                    userManager.CreateAsync(Admin, "P@ssw0rd").Wait();

                    userManager.AddToRoleAsync(Admin, "Adimn").Wait();

                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seed Faild : {ex}");
                return false;
            }
            
        }
    }
}
