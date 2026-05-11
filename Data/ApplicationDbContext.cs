using Eventhandler.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eventhandler.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<EventValidation> EventValidations { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<UserPreferences> UserPreferences { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== CONFIGURATION COMPANY =====
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(255).ValueGeneratedNever();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Siret).HasMaxLength(14);
            entity.Property(e => e.VatNumber).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Website).HasMaxLength(255);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt);

            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Email);
        });

        // ===== CONFIGURATION EVENT =====
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.EventDate).IsRequired();
            entity.Property(e => e.EndDate);
            entity.Property(e => e.Location).HasMaxLength(300);
            entity.Property(e => e.ExactAddress).HasMaxLength(500);
            entity.Property(e => e.Latitude).HasColumnType("decimal(10,8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(11,8)");
            entity.Property(e => e.MaxParticipants).HasDefaultValue(100);
            entity.Property(e => e.CurrentParticipants).HasDefaultValue(0);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");

            // CompanyId en string
            entity.Property(e => e.CompanyId).IsRequired().HasMaxLength(255);

            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Status).HasDefaultValue("PENDING").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.ValidatedAt);
            entity.Property(e => e.ValidatedBy).HasMaxLength(255);
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            entity.Property(e => e.IsVisible).HasDefaultValue(false);
            entity.Property(e => e.FavoritesCount).HasDefaultValue(0);
            entity.Property(e => e.UpdatedAt);

            // Relations
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index
            entity.HasIndex(e => e.CompanyId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.EventDate);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.IsVisible);
        });

        // ===== CONFIGURATION COMMENT =====
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.EventId).IsRequired();
            entity.Property(c => c.UserId).IsRequired().HasMaxLength(255);
            entity.Property(c => c.UserType).HasDefaultValue("CLIENT").HasMaxLength(50);
            entity.Property(c => c.Content).IsRequired().HasMaxLength(1000);
            entity.Property(c => c.Rating);
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(c => c.IsDeleted).HasDefaultValue(false);

            entity.HasOne(c => c.Event)
                .WithMany(e => e.Comments)
                .HasForeignKey(c => c.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => c.EventId);
            entity.HasIndex(c => c.UserId);
            entity.HasIndex(c => c.CreatedAt);
        });

        // ===== CONFIGURATION FAVORITE =====
        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(f => f.Id);

            entity.Property(f => f.EventId).IsRequired();
            entity.Property(f => f.UserId).IsRequired().HasMaxLength(255);
            entity.Property(f => f.UserType).HasDefaultValue("CLIENT").HasMaxLength(50);
            entity.Property(f => f.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(f => f.Event)
                .WithMany(e => e.Favorites)
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(f => new { f.EventId, f.UserId }).IsUnique();
            entity.HasIndex(f => f.UserId);
        });

        // ===== CONFIGURATION NOTIFICATION =====
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);

            entity.Property(n => n.UserId).IsRequired().HasMaxLength(255);
            entity.Property(n => n.UserType).HasDefaultValue("CLIENT").HasMaxLength(50);
            entity.Property(n => n.Type).HasMaxLength(50);
            entity.Property(n => n.Title).IsRequired().HasMaxLength(255);
            entity.Property(n => n.Content).IsRequired().HasMaxLength(2000);
            entity.Property(n => n.IsRead).HasDefaultValue(false);
            entity.Property(n => n.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(n => n.SentAt);
            entity.Property(n => n.ReferenceId);
            entity.Property(n => n.ReferenceType).HasMaxLength(50);

            entity.HasIndex(n => n.UserId);
            entity.HasIndex(n => n.IsRead);
            entity.HasIndex(n => n.CreatedAt);
        });

        // ===== CONFIGURATION EVENTVALIDATION =====
        modelBuilder.Entity<EventValidation>(entity =>
        {
            entity.HasKey(ev => ev.Id);

            entity.Property(ev => ev.EventId).IsRequired();
            entity.Property(ev => ev.Status).IsRequired().HasMaxLength(50).HasDefaultValue("PENDING");
            entity.Property(ev => ev.Comments).HasMaxLength(1000);
            entity.Property(ev => ev.ValidatedBy).HasMaxLength(255);
            entity.Property(ev => ev.ValidationDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(ev => ev.Event)
                .WithMany(e => e.EventValidations)
                .HasForeignKey(ev => ev.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(ev => ev.EventId);
            entity.HasIndex(ev => ev.Status);
        });

        // ===== CONFIGURATION USERPROFILE =====
        // ===== CONFIGURATION USERPROFILE =====
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.BirthDate);

            // ✅ Configuration correcte pour enum
            entity.Property(e => e.Role)
                .HasDefaultValue(UserRole.CLIENT)
                .HasConversion<int>();  // Stocker l'enum comme int

            entity.Property(e => e.ProfileCompleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.Role);
        });

        // ===== CONFIGURATION USERPREFERENCES =====
        modelBuilder.Entity<UserPreferences>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UserId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PreferredCategories).HasMaxLength(500);
            entity.Property(e => e.PreferredCities).HasMaxLength(500);
            entity.Property(e => e.Language).HasDefaultValue("fr").HasMaxLength(10);
            entity.Property(e => e.Theme).HasMaxLength(20);
            entity.Property(e => e.EmailNotifications).HasDefaultValue(true);
            entity.Property(e => e.PushNotifications).HasDefaultValue(true);
            entity.Property(e => e.EventReminders).HasDefaultValue(true);
            entity.Property(e => e.NewEventAlerts).HasDefaultValue(true);
            entity.Property(e => e.FavoriteEventUpdates).HasDefaultValue(true);
            entity.Property(e => e.ProfileVisible).HasDefaultValue(true);
            entity.Property(e => e.AllowComments).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.UserId).IsUnique();
        });
    }
}