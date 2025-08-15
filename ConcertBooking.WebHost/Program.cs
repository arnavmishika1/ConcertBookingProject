using ConcertBooking.Entities;
using ConcertBooking.Repositories;
using ConcertBooking.Repositories.Implementations;
using ConcertBooking.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultString"),
b => b.MigrationsAssembly("ConcertBooking.WebHost")));


// With this AddDefaultIdentity method, we are configuring the Identity system to use the ApplicationUser class
// With this we don't need to set paths for razor pages, because it will automatically set the paths for Identity pages
// Token passed is also done by AddDefaultIdentity method

// They are basically of 3 types:
// 1. AddIdentity: It is used to add Identity services to the application
//    contains more specifications than AddDefaultIdentity, we can add roles, customize the Identity system
// 2. AddDefaultIdentity: It is used to add Identity services with default settings
//    Minimum specifications can be set using this method, cannot add roles, cannot fully customize the Identity system
// 3. AddIdentityCore: It is used to add Identity services with custom settings
//    It is used to add Identity services without any default settings, we can fully customize the Identity system

builder.Services.AddIdentity<ApplicationUser, IdentityRole>
    (/*options => options.SignIn.RequireConfirmedAccount = true*/)
    .AddDefaultTokenProviders() // This is used to generate tokens for email confirmation and password reset
    .AddEntityFrameworkStores<ApplicationDbContext>(); // means where to store the user data,
                                                       // ApplicationDbContext will tell where to store the user data


// When we use AddIdentity, it will not add paths for Identity pages automatically
// So we need to configure cookie to match paths for Identity pages
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login"; // Path for login page
    options.LogoutPath = "/Identity/Account/Logout"; // Path for logout page
    options.AccessDeniedPath = "/Identity/Account/AccessDenied"; // Path for access denied page
});



// For seeding the database with initial data of admin user and roles
builder.Services.AddScoped<IDbInitial, DbInitial>();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IVenueRepo, VenueRepo>();
builder.Services.AddScoped<IArtistRepo, ArtistRepo>();
builder.Services.AddScoped<IConcertRepo, ConcertRepo>();
builder.Services.AddScoped<IUtilityRepo, UtilityRepo>();
builder.Services.AddScoped<ITicketRepo, TicketRepo>();
builder.Services.AddScoped<IEmailSender, EmailSender>(); // This is used to send emails for email confirmation and password reset
builder.Services.AddScoped<IBookingRepo, BookingRepo>();


builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddRazorPages();

// modern approach
//builder.Services.AddHttpContextAccessor();  // Preferred way

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

DataSeeding();

void DataSeeding()
{
    using(var scope = app.Services.CreateScope())
    {
        var _dbRepo = scope.ServiceProvider.GetRequiredService<IDbInitial>();
        _dbRepo.Seed();
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
