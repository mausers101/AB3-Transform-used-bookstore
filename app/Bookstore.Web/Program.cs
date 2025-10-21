
using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity;

namespace Bookstore.Web
{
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
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllersWithViews();

            // Add logging
            builder.Services.AddLogging();

            // Configure connection strings
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

            // Configure Entity Framework 6
            Database.SetInitializer<Bookstore.Data.ApplicationDbContext>(new Bookstore.Data.BookstoreDbInitializer());

            // Configure application settings
            builder.Services.Configure<AppSettings>(options =>
            {
                options.Environment = builder.Configuration["Environment"] ?? "Development";
                options.ServicesAuthentication = builder.Configuration["Services:Authentication"] ?? "local";
                options.ServicesDatabase = builder.Configuration["Services:Database"] ?? "local";
                options.ServicesFileService = builder.Configuration["Services:FileService"] ?? "local";
                options.ServicesImageValidationService = builder.Configuration["Services:ImageValidationService"] ?? "local";
                options.ServicesLoggingService = builder.Configuration["Services:LoggingService"] ?? "local";
                options.AuthenticationCognitoLocalClientId = builder.Configuration["Authentication:Cognito:LocalClientId"];
                options.AuthenticationCognitoAppRunnerClientId = builder.Configuration["Authentication:Cognito:AppRunnerClientId"];
                options.AuthenticationCognitoMetadataAddress = builder.Configuration["Authentication:Cognito:MetadataAddress"];
                options.AuthenticationCognitoCognitoDomain = builder.Configuration["Authentication:Cognito:CognitoDomain"];
                options.FilesBucketName = builder.Configuration["Files:BucketName"];
                options.FilesCloudFrontDomain = builder.Configuration["Files:CloudFrontDomain"];
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Global error handling
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
                    if (exceptionFeature?.Error != null)
                    {
                        logger.LogError(exceptionFeature.Error, "Unhandled exception occurred");
                    }
                });
            });

            app.Run();
        }
    }
}
