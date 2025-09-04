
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
using Newtonsoft.Json;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Register DbContext for Entity Framework 6
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            System.Data.Entity.Database.SetInitializer<System.Data.Entity.DbContext>(null);
            builder.Services.AddSingleton<System.Data.Entity.DbContext>(provider =>
                new System.Data.Entity.DbContext(connectionString ?? "name=BookstoreDatabaseConnection"));

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Configure MVC options here if needed
                    options.EnableEndpointRouting = false;
                });

            // Add bundling services (replacement for BundleConfig)
            builder.Services.AddMvcCore(); // Use MvcCore instead of WebOptimizer

            // Add services from Web.config appSettings
            ConfigureAppServices(builder);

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

                // Configure static files
                app.UseStaticFiles();

                app.UseRouting();

                app.UseAuthorization();
                
                // Register the default route (replacement for RouteConfig)
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register area routes if needed
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Configure global exception handling
                app.UseExceptionHandler(errorApp => {
                    errorApp.Run(async context => {
                        var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
                        var logger = loggerFactory.CreateLogger("GlobalExceptionHandler");
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();

                        if (exceptionHandlerPathFeature?.Error != null)
                        {
                            logger.LogError(exceptionHandlerPathFeature.Error, "Unhandled exception");
                        }

                        await Task.CompletedTask;
                    });
                });

                app.Run();
            }

            private static void ConfigureAppServices(WebApplicationBuilder builder)
            {
                // Configure services based on environment settings from Web.config
                var environment = builder.Configuration["Environment"] ?? "Development";
                var authService = builder.Configuration["Services/Authentication"] ?? "local";
                var dbService = builder.Configuration["Services/Database"] ?? "local";
                var fileService = builder.Configuration["Services/FileService"] ?? "local";
                var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

                // Configure authentication services
                if (authService == "aws")
                {
                    // AWS Cognito authentication would be configured here
                    // Using values from Configuration
                }

                // Configure file services
                if (fileService == "aws")
                {
                    // AWS S3 file services would be configured here
                    // Using values from Configuration
                }

                // Configure logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();

                if (environment == "Development")
                {
                    builder.Logging.AddDebug();
                }
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }