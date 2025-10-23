using BusinessLogic.Services;
using BusinessLogic.Services.impl;
using DataAccess.Interceptor;
using DataAccess.Models;
using DataAccess.Repositories;
using DataAccess.Repositories.impl;
using Microsoft.EntityFrameworkCore;
using Presentation.Models;

namespace Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register db context
            //builder.Services.AddDbContext<FunewsManagementContext>(
            //    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DBContext")));

            builder.Services.Configure<AdminAccount>(builder.Configuration.GetSection("DefaultAdminCredentials"));
            builder.Services.AddScoped<AuditingInterceptor>();
            // Register DbContext and add the interceptor here
            builder.Services.AddDbContext<FunewsManagementContext>((serviceProvider, options) =>
            {
                // Get the interceptor from the service provider
                var interceptor = serviceProvider.GetRequiredService<AuditingInterceptor>();

                options.UseSqlServer(builder.Configuration.GetConnectionString("DBContext"))
                       .AddInterceptors(interceptor); //  Add interceptor here
            });
            //builder.Services.ConfigureApplicationCookie(options =>
            //{
            //    options.LoginPath = "/Auth/Login";
            //});

            // Bind AdminAccount settings from configuration

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
            builder.Services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ITagRepository, TagRepository>();

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ITagService, TagService>();
            builder.Services.AddScoped<ISystemAccountService, SystemAccountService>();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });

            // Register HttpContextAccessor
            builder.Services.AddHttpContextAccessor();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
