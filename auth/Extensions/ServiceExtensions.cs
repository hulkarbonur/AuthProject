using Application.Services;
using Infrastruture.Persistence;
using Microsoft.EntityFrameworkCore;

namespace auth.Extensions
{
   
    public static class ServiceExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // PostgreSQL database
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<UserService>();
            services.AddScoped<PasswordHasher>();
            services.AddScoped<AuthService>();
            services.AddScoped<UserService>();
            services.AddScoped<ProductService>();
            services.AddScoped<OrderService>();
            services.AddScoped<UserService>();
        }
    }
}