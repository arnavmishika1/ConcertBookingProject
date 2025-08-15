using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Identity: Is a memebership program that allows you to add login functionality to your application
// It provides Authentication and Authorization features
// Authorization: Granting permissions to a user based on their role or identity

// Authentication: Verifying the identity of a user
// To implement authentication, first need to add user information to the database
// For Register we use IdentityUser class
// IdentityUser Class:
// Provides inbuilt properties like Id, UserName, Email, PasswordHash, etc.

// To add custom properties we create a new class that inherits from IdentityUser


// Identity already have some tables in it like:
// AspNetUsers, AspNetRoles, AspNetUserRoles, AspNetUserClaims, etc.

// SigninManager Class: Checks if user signed in or not. Also provides methods to sign in, sign out, etc.

// UserManager Class: Provides methods to manage users like creating user, deleting user, updating user, etc.
// Store user data in database, get user data from database and add/assign role to user


// IdentityRole: It has Two properties - Id and Name

// Claim: Peace of information of user
// ClaimsIdentity: List of claims List<Claim>

namespace ConcertBooking.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? Address { get; set; }
        public string? PinCode { get; set; }
    }
}
