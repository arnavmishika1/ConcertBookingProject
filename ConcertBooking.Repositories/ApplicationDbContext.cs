using ConcertBooking.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.Repositories
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options) { }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Concert> Concerts { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
    }
}


// If you are not using Identity then you can use DbContext directly
// If you are using Identity then you need to inherit from IdentityDbContext<ApplicationUser>
// if We directly inherit from IdentityDbContext class only
// then it will only access the IdentityUser class not ApplicationUser class
// means it will associate the Identity tables with IdentityUser class
// So we need to tell it to use ApplicationUser class
// by using IdentityDbContext<ApplicationUser> class
// Now when we apply migrations it will create the Identity tables with ApplicationUser class
