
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
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                // Use default connection string from Web.config if not in appsettings.json
                connectionString = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
                // You can use this connection string with EntityFramework 6
            }

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews(options => {
                options.EnableEndpointRouting = true;
            });

            // Register areas
            builder.Services.Configure<RouteOptions>(options =>
            {
                options.LowercaseUrls = true;
                options.AppendTrailingSlash = true;
            });

            // Register filters (equivalent to FilterConfig.RegisterGlobalFilters)
            builder.Services.AddMvc(options =>
            {
                // Add any global filters here if needed
            });

            // Add bundling services (equivalent to BundleConfig.RegisterBundles)
// Note: For bundling in .NET Core, consider using tools like WebOptimizer
            // builder.Services.AddWebOptimizer();

            // Configure logging based on environment
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add NLog if it was used in the original app
            // builder.Logging.AddNLog();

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

            // Global error handling
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "An unhandled exception occurred");

                    await context.Response.WriteAsync("An error occurred. Please try again later.");
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Register routes (equivalent to RouteConfig.RegisterRoutes)
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }

        // Helper methods to access configuration values from Web.config
        public static string GetAppSetting(string key, string defaultValue = null)
        {
            return Configuration[$"AppSettings:{key}"] ?? defaultValue;
        }

        public static string GetConnectionString(string name)
        {
            return Configuration.GetConnectionString(name);
        }

        // Environment settings from Web.config
        public static string Environment => GetAppSetting("Environment", "Development");

        // Service configuration
        public static class Services
        {
            public static string Authentication => GetAppSetting("Services/Authentication", "local");
            public static string Database => GetAppSetting("Services/Database", "local");
            public static string FileService => GetAppSetting("Services/FileService", "local");
            public static string ImageValidationService => GetAppSetting("Services/ImageValidationService", "local");
            public static string LoggingService => GetAppSetting("Services/LoggingService", "local");
        }

        // Authentication settings
        public static class Authentication
        {
            public static class Cognito
            {
                public static string LocalClientId => GetAppSetting("Authentication/Cognito/LocalClientId");
                public static string AppRunnerClientId => GetAppSetting("Authentication/Cognito/AppRunnerClientId");
                public static string MetadataAddress => GetAppSetting("Authentication/Cognito/MetadataAddress");
                public static string CognitoDomain => GetAppSetting("Authentication/Cognito/CognitoDomain");
            }
        }

        // File settings
        public static class Files
        {
            public static string BucketName => GetAppSetting("Files/BucketName");
            public static string CloudFrontDomain => GetAppSetting("Files/CloudFrontDomain");
        }
    }
}