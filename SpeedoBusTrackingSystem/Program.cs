
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Staff sign-in: the session ends after 15 minutes without activity.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SpeedoBus.Staff";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.LoginPath = "/Staff/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        options.SlidingExpiration = true;

        // Restart the 15 minutes on every request.
        options.Events.OnValidatePrincipal = context =>
        {
            context.ShouldRenew = true;
            return Task.CompletedTask;
        };

        // A cookie that is still sent but no longer valid means the session expired.
        options.Events.OnRedirectToLogin = context =>
        {
            var expired = context.Request.Cookies.ContainsKey(context.Options.Cookie.Name!);
            var url = context.Request.PathBase + "/Staff/Login" + (expired ? "?state=expired" : "");
            context.Response.Redirect(url);
            return Task.CompletedTask;
        };
    });

// Connect to MySQL Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")!
    )
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        Console.WriteLine("MySQL Connected: " + db.Database.CanConnect());
    }
    catch (Exception ex)
    {
        Console.WriteLine("MySQL Error: " + ex.Message);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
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
    pattern: "{controller=Staff}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
