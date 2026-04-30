using Microsoft.EntityFrameworkCore;
using Pastebin.API.Models;

namespace Pastebin.API.Data;

public class PastebinDbContext : DbContext
{
    public PastebinDbContext(DbContextOptions<PastebinDbContext> options) : base(options)
    {
    }

    public DbSet<Paste> Pastes => Set<Paste>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Paste>(entity =>
        {
            entity.ToTable("pastes");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(p => p.Code)
                .HasColumnName("code")
                .HasMaxLength(8)
                .IsRequired();

            entity.HasIndex(p => p.Code).IsUnique();

            entity.Property(p => p.Content)
                .HasColumnName("content")
                .IsRequired();

            entity.Property(p => p.Language)
                .HasColumnName("language")
                .HasMaxLength(50)
                .HasDefaultValue("plaintext");

            entity.Property(p => p.ViewCount)
                .HasColumnName("view_count")
                .HasDefaultValue(0);

            entity.Property(p => p.ExpiresAt)
                .HasColumnName("expires_at");

            entity.Property(p => p.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("NOW()");
        });
    }
}