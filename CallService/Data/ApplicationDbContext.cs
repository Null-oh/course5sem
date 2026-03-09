using CallService.Models;
using Microsoft.EntityFrameworkCore;

namespace CallService.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Call> Calls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Call>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Uid).IsRequired();
            entity.Property(e => e.Caller).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Reciever).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Duration).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
            
            entity.HasIndex(e => e.Uid).IsUnique();
            
            entity.HasIndex(e => e.Caller);
            entity.HasIndex(e => e.Reciever);
        });
    }
}