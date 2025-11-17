using FileUploader.Core.Entities;
using FileUploader.Infrastructure.Mapper;
using Microsoft.EntityFrameworkCore;

namespace FileUploader.Infrastructure.Persistence
{
    public class DataPersistenceDbContxt(DbContextOptions<DataPersistenceDbContxt> option) : DbContext(option)
    {
        public virtual DbSet<FileModelResult> Files { get; set; }
        public virtual DbSet<ApiKey> ApiKeys { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<TaskLog> JobLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder cfg)
        {

            cfg.ApplyConfiguration(new ApiConfig());
            base.OnModelCreating(cfg);
        }
    }
}
