using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using NLog;
using NLog.Extensions.Logging;
using Owin;
using System;
using System.IO;
using Autofac;


[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Configure NLog
                var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "nlog.config");
                if (File.Exists(configPath))
                {
                    LogManager.LoadConfiguration(configPath);
                }
                else
                {
                    // Default configuration if config file doesn't exist
                    var config = new NLog.Config.LoggingConfiguration();
                    var logConsole = new NLog.Targets.ConsoleTarget("logconsole");
                    config.AddRule(LogLevel.Info, LogLevel.Fatal, logConsole);
                    LogManager.Configuration = config;
                }

                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                // Fallback logging if configuration fails
                Console.WriteLine($"Error initializing logging: {ex.Message}");
            }
        }
    }

    public class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Load and configure application settings
                // This is a placeholder implementation
                LogManager.GetCurrentClassLogger().Info("Configuration initialized");
            }
            catch (Exception ex)
            {
                // Log configuration errors
                LogManager.GetCurrentClassLogger().Error(ex, "Error initializing configuration");
                Console.WriteLine($"Error initializing configuration: {ex.Message}");
            }
        }
    }

    public class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Configure dependency injection
                var builder = new ContainerBuilder();

                // Register services
                // builder.RegisterType<YourService>().As<IYourService>();

                var container = builder.Build();
                app.UseAutofacMiddleware(container);

                LogManager.GetCurrentClassLogger().Info("Dependency injection configured");
            }
            catch (Exception ex)
            {
                // Log dependency injection errors
                LogManager.GetCurrentClassLogger().Error(ex, "Error configuring dependency injection");
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }

    public class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication
                // This is a placeholder implementation

                LogManager.GetCurrentClassLogger().Info("Authentication configured");
            }
            catch (Exception ex)
            {
                // Log authentication errors
                LogManager.GetCurrentClassLogger().Error(ex, "Error configuring authentication");
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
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