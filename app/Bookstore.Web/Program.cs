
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
using System.Data.Entity;
using WebOptimizer;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Configure connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");

            // Add Entity Framework (not upgrading to EF Core per requirements)
            // This would typically be replaced with builder.Services.AddDbContext in .NET Core

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Register filters (equivalent to FilterConfig.RegisterGlobalFilters)
            builder.Services.AddMvc(options =>
            {
                // Add global filters here if needed
            });

            // Add bundling and minification services
            builder.Services.AddWebOptimizer(pipeline =>
            {
                // Configure bundles here (equivalent to BundleConfig.RegisterBundles)
            });

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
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
                app.UseWebOptimizer(); // For bundling and minification

                app.UseRouting();

                app.UseAuthorization();

                // Register routes (equivalent to RouteConfig.RegisterRoutes)
                app.UseEndpoints(endpoints =>
                {
                    // Register areas (equivalent to AreaRegistration.RegisterAllAreas)
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }

    // Extension methods to simplify accessing configuration values
    public static class ConfigurationExtensions
    {
        public static string GetAppSetting(this IConfiguration configuration, string key)
        {
            return configuration[$"AppSettings:{key}"];
        }

        public static string GetServiceSetting(this IConfiguration configuration, string key)
        {
            return configuration[$"Services:{key}"];
        }
    }