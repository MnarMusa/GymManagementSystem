using Gym.Contexts;
<<<<<<< HEAD
using Gym.Profiles;
=======
>>>>>>> 866bff41fc44effed57fdd221f78ba8184090e87
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.Serviices.Classes;
using Gym.Serviices.Interfaces;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace Gym
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<GymDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );
            
            // Repositories
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();

            // Services
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
<<<<<<< HEAD
            builder.Services.AddAutoMapper(o=>
            {
                o.AddProfile(new MappingProfile());
            });
=======
>>>>>>> 866bff41fc44effed57fdd221f78ba8184090e87

            var app = builder.Build();
            


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
