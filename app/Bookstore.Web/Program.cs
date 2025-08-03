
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
using System.Data.Entity.SqlServer;
using System.Data.Entity.Infrastructure;
using WebOptimizer;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Set up database connection
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            Database.DefaultConnectionFactory = new SqlConnectionFactory(connectionString);

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews();

            // Register filters (equivalent to FilterConfig.RegisterGlobalFilters)
            builder.Services.AddMvc(options => {
                // Add any global filters here if needed
            }).AddJsonOptions(options => {
                // Configure JSON serialization if needed
            });

            // Add bundling functionality (alternative to BundleConfig)
            builder.Services.AddWebOptimizer(pipeline =>
            {
                // Configure your bundles here
                // Example: pipeline.AddJavaScriptBundle("/js/bundle.js", "js/**/*.js");
            });

            // Add configuration settings from Web.config appSettings
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string>
            {
                { "ClientValidationEnabled", "true" },
                { "Environment", "Development" },
                { "Services/Authentication", "local" },
                { "Services/Database", "local" },
                { "Services/FileService", "local" },
                { "Services/ImageValidationService", "local" },
                { "Services/LoggingService", "local" },
                { "Authentication/Cognito/LocalClientId", "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']" },
                { "Authentication/Cognito/AppRunnerClientId", "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']" },
                { "Authentication/Cognito/MetadataAddress", "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']" },
                { "Authentication/Cognito/CognitoDomain", "[Retrieved from AWS Systems Manager Parameter Store when Services/Authentication == 'aws']" },
                { "Files/BucketName", "[Retrieved from AWS Systems Manager Parameter Store when Services/FileService == 'aws']" },
                { "Files/CloudFrontDomain", "[Retrieved from AWS Systems Manager Parameter Store when Services/FileService == 'aws']" }
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Configure global error handling
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "Unhandled exception");
                    await Task.CompletedTask;
                });
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseWebOptimizer(); // For bundling and minification

            app.UseRouting();

            // Add authentication before authorization
            app.UseAuthentication();
            app.UseAuthorization();

            // Register routes (equivalent to RouteConfig.RegisterRoutes)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register area routes if needed
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // This is a placeholder for the ApplicationDbContext
    // Replace with your actual DbContext implementation
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
            : base("name=BookstoreDatabaseConnection")
        {
        }

        // Define your DbSets here
    }
}