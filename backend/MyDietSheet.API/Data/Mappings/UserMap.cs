using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyDietSheet.API.Models;

namespace MyDietSheet.API.Data.Mappings;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Table
        builder.ToTable("Users");

        // Primary key
        builder.HasKey(x => x.Id);

        // Username column
        builder.Property(x => x.Username)
            .IsRequired()
            .HasMaxLength(50);
        builder.HasIndex(x => x.Username)
            .IsUnique();

        // Email column
        builder.Property(x => x.Email)
            .IsRequired();
        builder.HasIndex(x => x.Email)
            .IsUnique();

        // Created_at column
        builder.Property(x => x.Created_at)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd();
    }
}
