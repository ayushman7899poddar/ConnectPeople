using ConnectPeople.Entity;
using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace ConnectPeople.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // table name
            builder.ToTable("users");

            // primary key
            builder.HasKey( u=> u.Id);

            builder.Property(u => u.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(u => u.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired(true);
            
            builder.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(100)
                .IsRequired(true);

            builder.Property(u => u.Phone)
                    .HasColumnName("phone")
                    .HasMaxLength(15)
                    .IsRequired(false);

            builder.Property(u => u.IsDeleted)
                    .HasColumnName("is_deleted");
            
            builder.Property(u => u.PasswordHash)
                    .HasColumnName("password_hash");
                
            builder.Property(u => u.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(u => u.RefreshToken)
                    .HasColumnName("refresh_token");

            builder.Property(u => u.RefreshTokenExpiry)
                    .HasColumnName("refresh_token_expiry");

        }
    }
}
