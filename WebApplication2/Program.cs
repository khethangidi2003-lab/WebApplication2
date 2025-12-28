using LibrarySystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Services;
namespace WebApplication2
{
    public class Program
    {
        public static async Task Main(string[] args)  // Changed to async
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add this with other services
            builder.Services.AddScoped<EmailService>();
            builder.Services.AddScoped<DueDateReminderService>();

            // ADD THIS LINE after builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<LibraryContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryConnection")));

            // Add Identity services
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<LibraryContext>()
            .AddDefaultTokenProviders()
            .AddDefaultUI(); // For Razor Pages UI (login/register)

            // Configure cookie settings
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.LogoutPath = "/Identity/Account/Logout";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                options.SlidingExpiration = true;
            });

            // Add authorization policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("RequireLibrarianRole",
                    policy => policy.RequireRole("Librarian"));
                options.AddPolicy("RequireMemberRole",
                    policy => policy.RequireRole("Member"));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // ==== CRITICAL: ADD THIS LINE ====
            app.UseAuthentication(); // THIS WAS MISSING!
            app.UseAuthorization();

            // ==== CRITICAL: ADD THIS LINE ====
            app.MapRazorPages(); // For Identity pages (login/register)

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // ==== OPTIONAL BUT RECOMMENDED: Seed database ====
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    // Seed roles and admin user
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

                    // Create roles
                    string[] roleNames = { "Librarian", "Member" };
                    foreach (var roleName in roleNames)
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                        {
                            await roleManager.CreateAsync(new IdentityRole(roleName));
                        }
                    }

                    // Create default admin
                    if (await userManager.FindByEmailAsync("admin@library.com") == null)
                    {
                        var admin = new ApplicationUser
                        {
                            UserName = "admin@library.com",
                            Email = "admin@library.com",
                            FirstName = "Admin",
                            LastName = "Librarian",
                            EmailConfirmed = true
                        };

                        var result = await userManager.CreateAsync(admin, "Admin@123");
                        if (result.Succeeded)
                        {
                            await userManager.AddToRoleAsync(admin, "Librarian");
                        }
                    }
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred seeding the DB.");
                }
            }

            app.Run();
        }
    }
}