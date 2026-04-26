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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== CONFIGURATION COMPANY =====
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.Name);
        });

        // ===== CONFIGURATION EVENT =====
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title).HasColumnName("Title").IsRequired().HasMaxLength(255);
            entity.Property(e => e.Description).HasColumnName("Description").HasMaxLength(2000);
            entity.Property(e => e.EventDate).HasColumnName("EventDate").IsRequired();
            entity.Property(e => e.EndDate).HasColumnName("EndDate");
            entity.Property(e => e.Location).HasColumnName("Location").HasMaxLength(500);
            entity.Property(e => e.ExactAddress).HasColumnName("ExactAddress").HasMaxLength(500);
            entity.Property(e => e.Latitude).HasColumnName("Latitude").HasColumnType("decimal(10,8)");
            entity.Property(e => e.Longitude).HasColumnName("Longitude").HasColumnType("decimal(11,8)");
            entity.Property(e => e.MaxParticipants).HasColumnName("MaxParticipants").IsRequired();
            entity.Property(e => e.CurrentParticipants).HasColumnName("CurrentParticipants").IsRequired();
            entity.Property(e => e.Price).HasColumnName("Price").HasColumnType("decimal(10,2)");
            entity.Property(e => e.CompanyId).HasColumnName("CompanyId").IsRequired();
            entity.Property(e => e.Category).HasColumnName("Category").HasMaxLength(100);
            entity.Property(e => e.ImageUrl).HasColumnName("ImageUrl").HasMaxLength(500);
            entity.Property(e => e.Status).HasColumnName("Status").HasDefaultValue("PENDING");
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.ValidatedAt).HasColumnName("ValidatedAt");
            entity.Property(e => e.ValidatedBy).HasColumnName("ValidatedBy").HasMaxLength(255);
            entity.Property(e => e.RejectionReason).HasColumnName("RejectionReason");
            entity.Property(e => e.IsVisible).HasColumnName("IsVisible").HasDefaultValue(true);
            entity.Property(e => e.FavoritesCount).HasColumnName("FavoritesCount").HasDefaultValue(0);

            // Relations
            entity.HasOne(e => e.Company)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.EventDate);
            entity.HasIndex(e => e.CompanyId);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => new { e.Latitude, e.Longitude });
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

            // Relations
            entity.HasOne(c => c.Event)
                .WithMany(e => e.Comments)
                .HasForeignKey(c => c.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index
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

            // Relations
            entity.HasOne(f => f.Event)
                .WithMany(e => e.Favorites)
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contrainte d'unicité (un utilisateur ne peut pas favoriser 2x le même événement)
            entity.HasIndex(f => new { f.EventId, f.UserId }).IsUnique();

            // Index
            entity.HasIndex(f => f.UserId);
        });

        // ===== CONFIGURATION NOTIFICATION =====
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);

            entity.Property(n => n.UserId).IsRequired().HasMaxLength(255);
            entity.Property(n => n.UserType).HasDefaultValue("CLIENT").HasMaxLength(50);
            entity.Property(n => n.Type).IsRequired().HasMaxLength(50);
            entity.Property(n => n.Title).IsRequired().HasMaxLength(255);
            entity.Property(n => n.Content).IsRequired().HasMaxLength(2000);
            entity.Property(n => n.IsRead).HasDefaultValue(false);
            entity.Property(n => n.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(n => n.SentAt);
            entity.Property(n => n.ReferenceId);
            entity.Property(n => n.ReferenceType).HasMaxLength(50);

            // Index
            entity.HasIndex(n => n.UserId);
            entity.HasIndex(n => n.IsRead);
            entity.HasIndex(n => n.CreatedAt);
            entity.HasIndex(n => n.Type);
        });

        // ===== CONFIGURATION EVENTVALIDATION =====
        modelBuilder.Entity<EventValidation>(entity =>
        {
            entity.HasKey(ev => ev.Id);

            entity.Property(ev => ev.EventId).IsRequired();
            entity.Property(ev => ev.ValidatedBy).HasMaxLength(255);
            entity.Property(ev => ev.ValidationDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(ev => ev.Comments).HasMaxLength(1000);
            entity.Property(ev => ev.Status).HasDefaultValue("PENDING").HasMaxLength(50);

            // Relations
            entity.HasOne(ev => ev.Event)
                .WithMany(e => e.Validations)
                .HasForeignKey(ev => ev.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index
            entity.HasIndex(ev => ev.EventId);
            entity.HasIndex(ev => ev.Status);
        });
    }
}