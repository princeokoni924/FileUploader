using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FileUploader.Infrastructure.Persistence
{
    public class DataPersistenceDbContextFactory : IDesignTimeDbContextFactory<DataPersistenceDbContxt>
    {
        public DataPersistenceDbContxt CreateDbContext(string[] args)
        {
            //locate appsettings.json in the API 
            var basePath = Directory.GetCurrentDirectory();
            var configPath = Path.Combine(basePath, "appsettings.json");

            if (!File.Exists(configPath))
            {

                configPath = Path.Combine(basePath, "../FileUploader.Api/appsettings.json");
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile(configPath, optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("Conns");

            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException(nameof(connectionString), "Connection string 'Conns' is missing.");

            var optionsBuilder = new DbContextOptionsBuilder<DataPersistenceDbContxt>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(DataPersistenceDbContxt).Assembly.FullName);
                sqlOptions.EnableRetryOnFailure();
            });

            return new DataPersistenceDbContxt(optionsBuilder.Options);
        }

    }
}
