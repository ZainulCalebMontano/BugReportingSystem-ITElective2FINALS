using BugReportingSystem_Montano.Data;
using BugReportingSystem_Montano.Services;
using BugReportingSystem_Montano.Services.Interfaces;
using BugReportingSystem_Montano.Services.PasswordValidators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    // Make built-in checks permissive; enforce custom checks via validator
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.SignIn.RequireConfirmedAccount = true;
})
    .AddRoles<IdentityRole>()
    .AddPasswordValidator<CustomPasswordValidator<IdentityUser>>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddScoped<IBugReportRepository, BugReportRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Apply migrations and seed admin role/user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        // Try to apply pending migrations at startup. If this fails due to DB permissions, we log a clear message.
        try
        {
            db.Database.Migrate();
            logger.LogInformation("Database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying database migrations. Ensure the connection string is correct and the account has access to the database. You can also run 'dotnet ef database update' or use the Apply Migrations button in the error page.");
            // Do NOT rethrow - allow the app to continue so the UI can show a friendly message instead of a hard crash.
        }

        try
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<IdentityUser>>();
            var cfg = builder.Configuration;
            var adminEmail = cfg["AdminUser:Email"] ?? "admin@example.com";
            var adminPassword = cfg["AdminUser:Password"] ?? "AA111@@@"; // must satisfy custom validator

            var adminRole = "Admin";
            if (!await roleMgr.RoleExistsAsync(adminRole))
            {
                await roleMgr.CreateAsync(new IdentityRole(adminRole));
            }

            var adminUser = await userMgr.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var res = await userMgr.CreateAsync(adminUser, adminPassword);
                if (res.Succeeded)
                {
                    await userMgr.AddToRoleAsync(adminUser, adminRole);
                    logger.LogInformation("Admin user created: {Email}", adminEmail);
                }
                else
                {
                    logger.LogWarning("Failed to create admin user: {Errors}", string.Join(';', res.Errors.Select(e => e.Description)));
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while creating the admin user/role.");
        }
    }
    catch (Exception ex)
    {
        // top-level scope error
        var loggerTop = services.GetRequiredService<ILogger<Program>>();
        loggerTop.LogError(ex, "Unexpected error during application startup initialization.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
