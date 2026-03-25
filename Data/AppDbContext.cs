using Microsoft.EntityFrameworkCore;
using NoteApp.API.Models;

namespace NoteApp.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Note> Notes { get; set; }
    public DbSet<NoteShare> NoteShares { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.Content).IsRequired();
            entity.HasMany(e => e.Shares)
                  .WithOne(s => s.Note)
                  .HasForeignKey(s => s.NoteId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NoteShare>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SharedWithEmail).IsRequired();
            entity.Property(e => e.Permission)
                  .HasConversion<string>();
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RecipientEmail).IsRequired();
            entity.HasIndex(e => e.RecipientEmail);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.Email).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });
    }
}
