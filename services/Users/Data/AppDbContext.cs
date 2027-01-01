using Microsoft.EntityFrameworkCore;
using Users.Entities;

namespace Users.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    
    public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Id)
                .ValueGeneratedNever();
            
            entity.Property(u => u.FirstName)
                .HasMaxLength(100);

            entity.Property(u => u.LastName)
                .HasMaxLength(100);

            entity.Property(u => u.DisplayName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.AvatarUrl)
                .HasMaxLength(2048);

            entity.Property(u => u.CreatedAt)
                .IsRequired();
        });
        
        modelBuilder.Entity<UserPreferences>(entity =>
        {
            entity.HasKey(p => p.UserId);

            entity.Property(p => p.UserId)
                .ValueGeneratedNever();

            entity.Property(p => p.TransportationMethod)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasOne(p => p.UserProfile)
                .WithOne(u => u.Preferences)
                .HasForeignKey<UserPreferences>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}