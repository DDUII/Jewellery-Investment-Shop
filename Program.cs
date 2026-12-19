using Assignment.Data;
using Assignment.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Assignment.Areas.Identity.Pages.Account.Manage;
using Stripe;
using Microsoft.Net.Http.Headers;
using Assignment.Services;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Text.Json;


using Assignment.Models;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Configure services
ConfigureServices(builder);

var app = builder.Build();

// Seed roles and users
SeedRolesAndUsers(app);

// Configure middleware and application pipeline
ConfigureMiddleware(app);

app.Run();

void ConfigureServices(WebApplicationBuilder builder)
{
    // Authentication
    builder.Services.AddAuthentication()
    .AddGoogle(googleOptions =>
    {
        googleOptions.ClientId = configuration["Authentication:Google:ClientId"];
        googleOptions.ClientSecret = configuration["Authentication:Google:ClientSecret"];
        googleOptions.Events.OnCreatingTicket = ctx =>
        {
            // Safely extract user info from Google
            var givenName = ctx.User.TryGetProperty("given_name", out var givenNameElement) ? givenNameElement.GetString() : string.Empty;
            var familyName = ctx.User.TryGetProperty("family_name", out var familyNameElement) ? familyNameElement.GetString() : string.Empty;
            var email = ctx.User.TryGetProperty("email", out var emailElement) ? emailElement.GetString() : string.Empty;

            if (!string.IsNullOrEmpty(givenName))
                ctx.Identity.AddClaim(new Claim("given_name", givenName));

            if (!string.IsNullOrEmpty(familyName))
                ctx.Identity.AddClaim(new Claim("family_name", familyName));

            if (!string.IsNullOrEmpty(email))
                ctx.Identity.AddClaim(new Claim(ClaimTypes.Email, email));

            return Task.CompletedTask;
        };
    });

    // Database contexts
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    connectionString += ";TrustServerCertificate=true";
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
    builder.Services.AddDbContext<AuthDbContext>(options => options.UseSqlServer(connectionString));
    builder.Services.AddDbContext<EliteDbContext>(options => options.UseSqlServer(connectionString));
    builder.Services.AddDbContext<InvestmentContext>(options =>options.UseSqlServer(connectionString));

    // Identity
    builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Lockout.MaxFailedAccessAttempts = 3;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

    // Email sender and other services
    builder.Services.AddTransient<IEmailSender, EmailSender>();
    builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
    builder.Services.AddScoped<SimulatedDeviceService>();

    // MVC
    builder.Services.AddControllersWithViews();
    builder.Services.AddRazorPages();

    // Identity options
    builder.Services.Configure<IdentityOptions>(options =>
    {
        options.Password.RequireUppercase = false;
    });

    // Cache, session, and SignalR
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(option =>
    {
        option.IdleTimeout = TimeSpan.FromSeconds(2000);
        option.Cookie.HttpOnly = true;
        option.Cookie.IsEssential = true;
    });
    builder.Services.AddSignalR();
}

void SeedRolesAndUsers(WebApplication app)
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        SeedRoles(services).Wait();
    }
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
	options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
	// Only loopback proxies are allowed by default.
	// Clear that restriction because forwarders are enabled by explicit configuration.
	options.KnownNetworks.Clear();
	options.KnownProxies.Clear();
});


void ConfigureMiddleware(WebApplication app)
{
	// Configure forwarded headers first
	app.UseForwardedHeaders(new ForwardedHeadersOptions
	{
		ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
	});

	if (app.Environment.IsDevelopment())
	{
		app.UseDeveloperExceptionPage();
	}
	else
	{
		app.UseExceptionHandler("/Home/Error");
		app.UseHsts();
	}

	app.UseHttpsRedirection();

	app.UseCookiePolicy(new CookiePolicyOptions()
	{
		MinimumSameSitePolicy = Microsoft.AspNetCore.Http.SameSiteMode.None,
		Secure = CookieSecurePolicy.Always
	});

	app.UseStaticFiles();

	app.UseRouting();
	app.UseAuthentication(); // Ensure this is before UseAuthorization
	app.UseAuthorization();
	app.UseSession();

	app.Use(async (context, next) =>
	{
		context.Response.GetTypedHeaders().CacheControl = new CacheControlHeaderValue()
		{
			NoCache = true,
			NoStore = true,
			MustRevalidate = true,
		};
		context.Response.Headers[HeaderNames.Pragma] = new string[] { "no-cache" };
		context.Response.Headers[HeaderNames.Expires] = new string[] { "0" };
		await next();
	});

	app.UseEndpoints(endpoints =>
	{
		endpoints.MapControllerRoute(
			name: "default",
			pattern: "{controller=Home}/{action=Index}/{id?}");
		endpoints.MapHub<TelemetryHub>("/telemetryHub");
	});

	app.MapRazorPages();
}



// seedroles admin
static async Task SeedRoles(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roleNames = { "ProductAdmin", "InvestAdmin", "PawningAdmin", "AccountAdmin", "AccountUser" };
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // Hardcoded admin users with their respective roles
    var adminUsersWithRoles = new List<(ApplicationUser user, string role)>
    {
        (new ApplicationUser { UserName = "product-admin@example.com", Email = "product-admin@example.com", FirstName = "Product", LastName = "Admin" }, "ProductAdmin"),
        (new ApplicationUser { UserName = "invest-admin@example.com", Email = "invest-admin@example.com", FirstName = "Invest", LastName = "Admin" }, "InvestAdmin"),
        (new ApplicationUser { UserName = "pawning-admin@example.com", Email = "pawning-admin@example.com", FirstName = "Pawning", LastName = "Admin" }, "PawningAdmin"),
        (new ApplicationUser { UserName = "account-admin@example.com", Email = "account-admin@example.com", FirstName = "Account", LastName = "Admin" }, "AccountAdmin")
    };

    // Hardcoded AccountUser sample users
    var accountUsers = new List<ApplicationUser>
    {
        new ApplicationUser { UserName = "user1@example.com", Email = "user1@example.com", FirstName = "John", LastName = "Doe", CreationDate = DateTime.Parse("2023-07-01") },
        new ApplicationUser { UserName = "user2@example.com", Email = "user2@example.com", FirstName = "Jane", LastName = "Smith", CreationDate = DateTime.Parse("2023-07-02") },
        new ApplicationUser { UserName = "user3@example.com", Email = "user3@example.com", FirstName = "Alice", LastName = "Johnson", CreationDate = DateTime.Parse("2023-07-02") },
        new ApplicationUser { UserName = "user4@example.com", Email = "user4@example.com", FirstName = "Bob", LastName = "Williams", CreationDate = DateTime.Parse("2023-07-03") },
        new ApplicationUser { UserName = "user5@example.com", Email = "user5@example.com", FirstName = "Charlie", LastName = "Brown", CreationDate = DateTime.Parse("2023-07-05") },
        new ApplicationUser { UserName = "user6@example.com", Email = "user6@example.com", FirstName = "David", LastName = "Jones", CreationDate = DateTime.Parse("2023-07-06") },
        new ApplicationUser { UserName = "user7@example.com", Email = "user7@example.com", FirstName = "Eve", LastName = "Davis", CreationDate = DateTime.Parse("2023-07-07") },
        new ApplicationUser { UserName = "user8@example.com", Email = "user8@example.com", FirstName = "Frank", LastName = "Miller", CreationDate = DateTime.Parse("2023-07-09") },
        new ApplicationUser { UserName = "user9@example.com", Email = "user9@example.com", FirstName = "Grace", LastName = "Garcia", CreationDate = DateTime.Parse("2023-07-10") },
        new ApplicationUser { UserName = "user10@example.com", Email = "user10@example.com", FirstName = "Hank", LastName = "Rodriguez", CreationDate = DateTime.Parse("2023-07-11") },
        new ApplicationUser { UserName = "user11@example.com", Email = "user11@example.com", FirstName = "Ivy", LastName = "Martinez", CreationDate = DateTime.Parse("2023-07-12") },
        new ApplicationUser { UserName = "user12@example.com", Email = "user12@example.com", FirstName = "Jack", LastName = "Hernandez", CreationDate = DateTime.Parse("2023-07-13") },
        new ApplicationUser { UserName = "user13@example.com", Email = "user13@example.com", FirstName = "Kathy", LastName = "Lopez", CreationDate = DateTime.Parse("2023-07-14") },
        new ApplicationUser { UserName = "user14@example.com", Email = "user14@example.com", FirstName = "Liam", LastName = "Gonzalez", CreationDate = DateTime.Parse("2023-07-15") },
        new ApplicationUser { UserName = "user15@example.com", Email = "user15@example.com", FirstName = "Mia", LastName = "Perez", CreationDate = DateTime.Parse("2023-07-16") },
        // Additional entries for 7-13
        new ApplicationUser { UserName = "user16@example.com", Email = "user16@example.com", FirstName = "Noah", LastName = "Thompson", CreationDate = DateTime.Parse("2023-07-13") },
        new ApplicationUser { UserName = "user17@example.com", Email = "user17@example.com", FirstName = "Oliver", LastName = "White", CreationDate = DateTime.Parse("2023-07-13") },
        new ApplicationUser { UserName = "user18@example.com", Email = "user18@example.com", FirstName = "Sophia", LastName = "Harris", CreationDate = DateTime.Parse("2023-07-13") },

        // Additional entries for 7-14
        new ApplicationUser { UserName = "user19@example.com", Email = "user19@example.com", FirstName = "Ava", LastName = "Clark", CreationDate = DateTime.Parse("2023-07-14") },
        new ApplicationUser { UserName = "user20@example.com", Email = "user20@example.com", FirstName = "Isabella", LastName = "Lewis", CreationDate = DateTime.Parse("2023-07-14") },

        // Additional entries for 7-17
        new ApplicationUser { UserName = "user21@example.com", Email = "user21@example.com", FirstName = "Lucas", LastName = "Robinson", CreationDate = DateTime.Parse("2023-07-17") },
        new ApplicationUser { UserName = "user22@example.com", Email = "user22@example.com", FirstName = "Mason", LastName = "Walker", CreationDate = DateTime.Parse("2023-07-17") },
        new ApplicationUser { UserName = "user23@example.com", Email = "user23@example.com", FirstName = "Ethan", LastName = "Hall", CreationDate = DateTime.Parse("2023-07-17") },
        new ApplicationUser { UserName = "user24@example.com", Email = "user24@example.com", FirstName = "Logan", LastName = "Young", CreationDate = DateTime.Parse("2023-07-17") },
        new ApplicationUser { UserName = "user25@example.com", Email = "user25@example.com", FirstName = "Aiden", LastName = "King", CreationDate = DateTime.Parse("2023-07-17") },
        new ApplicationUser { UserName = "user26@example.com", Email = "user26@example.com", FirstName = "Benjamin", LastName = "Wright", CreationDate = DateTime.Parse("2023-07-17") },
        new ApplicationUser { UserName = "user27@example.com", Email = "user27@example.com", FirstName = "James", LastName = "Scott", CreationDate = DateTime.Parse("2023-07-17") },

        // 2022 additions
        new ApplicationUser { UserName = "user28@example.com", Email = "user28@example.com", FirstName = "Anna", LastName = "Taylor", CreationDate = DateTime.Parse("2022-01-05") },
        new ApplicationUser { UserName = "user29@example.com", Email = "user29@example.com", FirstName = "Brian", LastName = "Moore", CreationDate = DateTime.Parse("2022-02-15") },
        new ApplicationUser { UserName = "user30@example.com", Email = "user30@example.com", FirstName = "Catherine", LastName = "Anderson", CreationDate = DateTime.Parse("2022-02-20") },
        new ApplicationUser { UserName = "user31@example.com", Email = "user31@example.com", FirstName = "Derek", LastName = "Martin", CreationDate = DateTime.Parse("2022-03-10") },
        new ApplicationUser { UserName = "user32@example.com", Email = "user32@example.com", FirstName = "Eleanor", LastName = "Thompson", CreationDate = DateTime.Parse("2022-04-07") },
        new ApplicationUser { UserName = "user33@example.com", Email = "user33@example.com", FirstName = "Francis", LastName = "Harris", CreationDate = DateTime.Parse("2022-05-22") },
        new ApplicationUser { UserName = "user34@example.com", Email = "user34@example.com", FirstName = "Grace", LastName = "Jackson", CreationDate = DateTime.Parse("2022-06-13") },
        new ApplicationUser { UserName = "user35@example.com", Email = "user35@example.com", FirstName = "Harry", LastName = "Clark", CreationDate = DateTime.Parse("2022-07-03") },
        new ApplicationUser { UserName = "user36@example.com", Email = "user36@example.com", FirstName = "Isabelle", LastName = "Rodriguez", CreationDate = DateTime.Parse("2022-08-19") },
        new ApplicationUser { UserName = "user37@example.com", Email = "user37@example.com", FirstName = "Jack", LastName = "Lewis", CreationDate = DateTime.Parse("2022-09-09") },
        new ApplicationUser { UserName = "user38@example.com", Email = "user38@example.com", FirstName = "Kylie", LastName = "Lee", CreationDate = DateTime.Parse("2022-10-25") },
        new ApplicationUser { UserName = "user39@example.com", Email = "user39@example.com", FirstName = "Liam", LastName = "Walker", CreationDate = DateTime.Parse("2022-11-05") },
        new ApplicationUser { UserName = "user40@example.com", Email = "user40@example.com", FirstName = "Monica", LastName = "Hall", CreationDate = DateTime.Parse("2022-12-15") },
        // Additional entries for 11-05
        new ApplicationUser { UserName = "user41@example.com", Email = "user41@example.com", FirstName = "Nathan", LastName = "Parker", CreationDate = DateTime.Parse("2022-11-05") },
        new ApplicationUser { UserName = "user42@example.com", Email = "user42@example.com", FirstName = "Oliver", LastName = "Evans", CreationDate = DateTime.Parse("2022-11-05") },
        new ApplicationUser { UserName = "user43@example.com", Email = "user43@example.com", FirstName = "Penny", LastName = "Wilson", CreationDate = DateTime.Parse("2022-11-05") },

        // Additional entries for 12-15
        new ApplicationUser { UserName = "user44@example.com", Email = "user44@example.com", FirstName = "Quincy", LastName = "Adams", CreationDate = DateTime.Parse("2022-12-15") },
        new ApplicationUser { UserName = "user45@example.com", Email = "user45@example.com", FirstName = "Rachel", LastName = "Johnson", CreationDate = DateTime.Parse("2022-12-15") },
        new ApplicationUser { UserName = "user46@example.com", Email = "user46@example.com", FirstName = "Samuel", LastName = "Thompson", CreationDate = DateTime.Parse("2022-12-15") },
        new ApplicationUser { UserName = "user47@example.com", Email = "user47@example.com", FirstName = "Tina", LastName = "Martinez", CreationDate = DateTime.Parse("2022-12-15") },
        new ApplicationUser { UserName = "user48@example.com", Email = "user48@example.com", FirstName = "Ulysses", LastName = "Garcia", CreationDate = DateTime.Parse("2022-12-15") },
        new ApplicationUser { UserName = "user49@example.com", Email = "user49@example.com", FirstName = "Victoria", LastName = "Robinson", CreationDate = DateTime.Parse("2022-12-15") },
    };

    try
    {
        foreach (var (adminUser, role) in adminUsersWithRoles)
        {
            if (await userManager.FindByNameAsync(adminUser.UserName) == null)
            {
                var createResult = await userManager.CreateAsync(adminUser, "HardcodedPassword123!"); // Use a strong password
                if (!createResult.Succeeded)
                {
                    throw new Exception($"Failed to create user {adminUser.UserName}. Errors: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
                await userManager.AddToRoleAsync(adminUser, role);
            }
        }

        // Seed AccountUser sample users
        foreach (var accountUser in accountUsers)
        {
            if (await userManager.FindByNameAsync(accountUser.UserName) == null)
            {
                var createResult = await userManager.CreateAsync(accountUser, "ChangeMe123!"); // Use the provided password
                if (!createResult.Succeeded)
                {
                    throw new Exception($"Failed to create user {accountUser.UserName}. Errors: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
                await userManager.AddToRoleAsync(accountUser, "AccountUser");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding roles: {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
        }
        throw; // rethrow the exception to ensure the application stops
    }
}
