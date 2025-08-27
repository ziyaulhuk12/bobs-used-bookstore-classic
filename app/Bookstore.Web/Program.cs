
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection strings from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Configure database connection string for EF6
// Note: We're not using AddDbContext here since it's for EF Core
            // Instead, we'll configure EF6 connection string in a different way
            // Connection string will be retrieved from configuration

            // Configure NLog
            builder.Logging.ClearProviders();
            builder.Logging.AddNLog();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews(options => {
                options.EnableEndpointRouting = true;
            });

            // Add app settings from Web.config
            builder.Services.Configure<AppSettings>(options => {
                options.Environment = builder.Configuration["Environment"] ?? "Development";
                options.ClientValidationEnabled = bool.Parse(builder.Configuration["ClientValidationEnabled"] ?? "true");
                options.ServicesAuthentication = builder.Configuration["Services/Authentication"] ?? "local";
                options.ServicesDatabase = builder.Configuration["Services/Database"] ?? "local";
                options.ServicesFileService = builder.Configuration["Services/FileService"] ?? "local";
                options.ServicesImageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                options.ServicesLoggingService = builder.Configuration["Services/LoggingService"] ?? "local";
            });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // This would be where FilterConfig.RegisterGlobalFilters would be applied
                });

            // Add session if needed
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options => {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add Newtonsoft.Json for serialization (as per constraints)
            builder.Services.AddControllers()
                .AddNewtonsoftJson();

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseSession();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Register routes
            app.UseEndpoints(endpoints => {
                // This replaces RouteConfig.RegisterRoutes
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Area registration
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    public class AppSettings
    {
        public string Environment { get; set; }
        public bool ClientValidationEnabled { get; set; }
        public string ServicesAuthentication { get; set; }
        public string ServicesDatabase { get; set; }
        public string ServicesFileService { get; set; }
        public string ServicesImageValidationService { get; set; }
        public string ServicesLoggingService { get; set; }
    }
}