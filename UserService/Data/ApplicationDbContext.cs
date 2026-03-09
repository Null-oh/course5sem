using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Uid)
                .IsRequired()
                .HasMaxLength(36);
                
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);
                
            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);
                
            entity.Property(e => e.Balance)
                .IsRequired()
                .HasDefaultValue(0f);
                
            entity.Property(e => e.TariffId)
                .HasDefaultValue("")
                .HasMaxLength(36);
                
            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("NOW()");
                
            entity.Property(e => e.UpdatedAt)
                .IsRequired(false);

            entity.HasIndex(e => e.Uid)
                .IsUnique();
                
            entity.HasIndex(e => e.PhoneNumber)
                .IsUnique();

            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Balance);
            entity.HasIndex(e => e.TariffId);
        });
    }
}