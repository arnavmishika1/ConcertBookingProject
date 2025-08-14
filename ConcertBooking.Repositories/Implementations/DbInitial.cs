using ConcertBooking.Entities;
using ConcertBooking.Infrastructure;
using ConcertBooking.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConcertBooking.Repositories.Implementations
{
    public class DbInitial : IDbInitial
    {
        // UserManager and RoleManager are used to manage users and roles in the application
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<IdentityRole> _roleManager;

        public DbInitial(UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public Task Seed()
        {
            //if (! await _roleManager.RoleExistsAsync(GlobalConfiguration.Admin_Role))
            if (!_roleManager.RoleExistsAsync(GlobalConfiguration.Admin_Role).GetAwaiter().GetResult())
            {
                // Create roles if they do not exist
                _roleManager.CreateAsync(new IdentityRole(GlobalConfiguration.Admin_Role)).GetAwaiter().GetResult();
                //await _roleManager.CreateAsync(new IdentityRole(GlobalConfiguration.Admin_Role));
                //await _roleManager.CreateAsync(new IdentityRole(GlobalConfiguration.User_Role));

                var user = new ApplicationUser()
                {
                    Email = "admin@gmail.com",
                    UserName = "admin@gmail.com",
                    //EmailConfirmed = true, // To bypass email confirmation
                };
                // Create user with password
                _userManager.CreateAsync(user, "Admin@123").GetAwaiter().GetResult(); // till now this is just a user with no role assigned
                _userManager.AddToRoleAsync(user, GlobalConfiguration.Admin_Role).GetAwaiter().GetResult(); // Assign admin role to the user
                // await _userManager.CreateAsync(user, "Admin@123"); 
                // await _userManager.AddToRoleAsync(user, GlobalConfiguration.Admin_Role); 

            }
            return Task.CompletedTask;
        }
    }
}
