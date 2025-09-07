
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
using Newtonsoft.Json;
using WebOptimizer;

namespace Bookstore
{
    // Routes configuration (equivalent to RouteConfig)
    public static class RouteConfig
    {
        public static void ConfigureRoutes(IEndpointRouteBuilder routes)
        {
            routes.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        }
    }

        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Configure connection string from Web.config
                // EF6 DbContext is used, which should be created with a connection string
                builder.Services.AddScoped<DbContext>(serviceProvider =>
                {
                    var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection") ??
                                          "name=BookstoreDatabaseConnection";
                    // Note: You should replace this with your actual DbContext implementation
                    // This is just a placeholder for the compilation to work
                    return null; // Should be: return new YourActualDbContext(connectionString);
                });

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register bundles (equivalent to BundleConfig.RegisterBundles)
                builder.Services.AddWebOptimizer(pipeline =>
                {
                    // Configure your bundles here
                    // Example: pipeline.AddCssBundle("/css/bundle", "wwwroot/css/**/*.css");
                });

                // Register areas (equivalent to AreaRegistration.RegisterAllAreas)
                builder.Services.AddMvc()
                    .AddMvcOptions(options =>
                    {
                        // Configure filters (equivalent to FilterConfig.RegisterGlobalFilters)
                        // Example: options.Filters.Add(new AuthorizeFilter());
                    });

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                builder.Logging.AddEventSourceLogger();

                // Add application settings from Web.config
                builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

                // Add connection strings
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Register your DbContext with the connection string
                    // Example: builder.Services.AddScoped<YourDbContext>(provider => new YourDbContext(connectionString));
                }

                //Added Services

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

                //Added Middleware

                // Configure error handling
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next();
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "Unhandled exception");
                        throw;
                    }
                });

                // Add WebOptimizer middleware (equivalent to BundleConfig)
                app.UseWebOptimizer();

                app.UseRouting();

                app.UseAuthorization();

                // Configure routes (equivalent to RouteConfig.RegisterRoutes)
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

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
            public string ServicesAuthentication { get; set; }
            public string ServicesDatabase { get; set; }
            public string ServicesFileService { get; set; }
            public string ServicesImageValidationService { get; set; }
            public string ServicesLoggingService { get; set; }
            public string AuthenticationCognitoLocalClientId { get; set; }
            public string AuthenticationCognitoAppRunnerClientId { get; set; }
            public string AuthenticationCognitoMetadataAddress { get; set; }
            public string AuthenticationCognitoCognitoDomain { get; set; }
            public string FilesBucketName { get; set; }
            public string FilesCloudFrontDomain { get; set; }
        }
    }
