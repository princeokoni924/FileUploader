using FileUploader.Core.Contract;
using FileUploader.Core.Contract.FactoryService;
using FileUploader.Infrastructure.Persistence;
using FileUploader.Infrastructure.Services.FactoryServiceLogic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FileUploader.Core.App_Start;
using CloudinaryDotNet;
using Microsoft.Extensions.Options;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FileUploader.Core.Entities.Appsetings;
using FileUploader.Infrastructure.Services.BackgroundTask;
using Microsoft.AspNetCore.Builder;
using Hangfire;
namespace FileUploader.Infrastructure.Services.ServiceExtension
{
    public static class ServiceRegistration
    {

        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration _cfg)
        {

            services.AddDbContext<DataPersistenceDbContxt>(_dbOptions =>
            {
                _dbOptions.UseSqlServer(_cfg.GetConnectionString("Conns"),
                    sqlOption =>
                    {
                        sqlOption.MigrationsAssembly(typeof(DataPersistenceDbContxt).Assembly.FullName);
                        sqlOption.EnableRetryOnFailure();
                    });
            });

            services.Configure<AppSettings>(_cfg.GetSection("Cloudinary"));
            // configure jwt 
            var jwt = _cfg.GetSection("JwtSettings");
            services.Configure<JwtSetting>(jwt);
            // get secret key
            var secretKey = Encoding.UTF8.GetBytes(jwt.Get<JwtSetting>()!.Key);
            services.AddAuthentication(opts =>
            {
                opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(validateTokena =>
            {
                validateTokena.RequireHttpsMetadata = false;
                validateTokena.SaveToken = true;
                validateTokena.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Get<JwtSetting>()!.Issuer,
                    ValidAudience = jwt.Get<JwtSetting>()!.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(secretKey),
                    ClockSkew = TimeSpan.FromHours(5)
                };
            });






            // Register Cloudinary instance
            services.AddSingleton(provider =>
            {
                var settings = provider.GetRequiredService<IOptions<AppSettings>>().Value;
                var account = new Account(
                    settings.CloudName,
                    settings.ApiKey,
                    settings.ApiSecret
                );
                var cloudinary = new Cloudinary(account);
                cloudinary.Api.Secure = true;
                return cloudinary;

            });

            services.AddHangfire(cfg =>
            {
                cfg.UseSimpleAssemblyNameTypeSerializer();
                cfg.UseRecommendedSerializerSettings();
                cfg.UseSqlServerStorage(_cfg.GetConnectionString("Conns"));

            });
            // register Services
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<Automaper>();
            });
            // register hangfire globally
            services.AddScoped<IExternalAuthService, ExternalAuthService>();
            services.AddHangfireServer(cfg =>
            {
                cfg.WorkerCount =  Environment.ProcessorCount *2;
                cfg.Queues = ["default", "file-upload"];
                cfg.ServerName = "localhost";
            });
            services.AddHttpClient();
            services.AddScoped<IJwtService, JwtService>();
            services.AddAuthorization();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IFactoryService, FactoryService>();
            services.AddScoped<IFileService, FileServices>();
            services.AddTransient<IApiKeyRepository, ApiKeyRepository>();
            services.AddScoped<IAppUserService, AppUserService>();
            services.AddScoped<ITaskLogRespository, TaskLogRepository>();
            services.AddScoped<GostWorkerHelpler>();
            //services.AddScoped<ITaskService, TaskService>();
            return services;
        }

        
        public static void UseHangFireService(this IApplicationBuilder app)
        {
            // register hangfire globally
            using var scope = app.ApplicationServices.CreateScope();
            var taskFilter = scope.ServiceProvider.GetRequiredService<GostWorkerHelpler>();
            GlobalJobFilters.Filters.Add(taskFilter);
            app.UseHangfireDashboard("/hangfire");
            //app.UseHangfireDashboard("", new DashboardOptions
            //{
            //    DashboardTitle = "File Uploader Background Jobs"
            //});

        }
    }
}
