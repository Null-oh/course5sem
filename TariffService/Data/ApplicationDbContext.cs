using Microsoft.EntityFrameworkCore;
using TariffService.Models;

namespace TariffService.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Tariff> Tariffs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tariff>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Uid)
                .IsRequired()
                .HasMaxLength(36);
                
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Minutes)
                .IsRequired()
                .HasDefaultValue(0);
                
            entity.Property(e => e.Messages)
                .IsRequired()
                .HasDefaultValue(0);
                
            entity.Property(e => e.Internet)
                .IsRequired()
                .HasDefaultValue(0f);
                
            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("NOW()");
                
            entity.Property(e => e.UpdatedAt)
                .IsRequired(false);

            entity.HasIndex(e => e.Uid)
                .IsUnique();
                
            entity.HasIndex(e => e.Name)
                .IsUnique();

            entity.HasIndex(e => e.Minutes);
            entity.HasIndex(e => e.Internet);
        });
    }
}