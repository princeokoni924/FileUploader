using FileUploader.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FileUploader.Infrastructure.Mapper
{
    public class ApiConfig : IEntityTypeConfiguration<ApiKey>
    {
        public void Configure(EntityTypeBuilder<ApiKey> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasOne(user => user.User)
              .WithMany(key => key.ApiKeys);

                     //.OnDelete(DeleteBehavior.Cascade); // optional

            builder.Property(a => a.Key)
                   .IsRequired();

            builder.Property(a => a.IsActive)
                   .HasDefaultValue(true);

        }
    }
}
