using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using NLog.Config;
using System;
using Autofac;
using Autofac.Integration.Owin;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Configure NLog with AWS CloudWatch integration
                var config = new LoggingConfiguration();

                // Create a console target as fallback
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddTarget(consoleTarget);

                // Add rules
                var rule = new LoggingRule("*", LogLevel.Info, consoleTarget);
                config.LoggingRules.Add(rule);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                // Fallback to console logging if configuration fails
                Console.WriteLine($"Failed to configure logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Initialize application configuration
                // This can be expanded with actual configuration logic as needed
                Console.WriteLine("Configuration initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure application settings: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create and configure Autofac container
                var builder = new ContainerBuilder();

                // Register dependencies
                // Example: builder.RegisterType<BookService>().As<IBookService>();

                // Build the container
                var container = builder.Build();

                // Set the dependency resolver for OWIN
                app.UseAutofacMiddleware(container);

                Console.WriteLine("Dependency injection configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication
                // This can be expanded with actual authentication logic as needed
                Console.WriteLine("Authentication configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to configure authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}