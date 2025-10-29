using StudentManagementSystem2025.Repository;
using StudentManagementSystem2025.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace StudentManagementSystem2025
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add session services
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromHours(2);
                    options.SlidingExpiration = true;
                });

            // Register your services
            builder.Services.AddScoped<IInvigilatorRepository, InvigilatorRepositoryImpl>();
            builder.Services.AddScoped<IStudentRepository, StudentRepositoryImpl>();
            builder.Services.AddScoped<IUserRepository, UserRepositoryImpl>();
            builder.Services.AddScoped<IInvigilatorService, InvigilatorServiceImpl>();
            builder.Services.AddScoped<IStudentService, StudentServiceImpl>();
            builder.Services.AddScoped<IUserService, UserServiceImpl>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // ADD THESE MIDDLEWARES (IN ORDER)
            app.UseSession(); // Add session middleware
            app.UseAuthentication(); // Add authentication middleware
            app.UseAuthorization(); // Authorization should come after authentication

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}