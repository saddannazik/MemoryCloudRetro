using MemoryCloudRetro.Models;
using Microsoft.EntityFrameworkCore;

namespace MemoryCloudRetro.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<GameSave> GameSaves => Set<GameSave>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(user => user.Id);

                entity.HasIndex(user => user.Username)
                    .IsUnique();

                entity.HasIndex(user => user.Email)
                    .IsUnique();

                entity.Property(user => user.Username)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(user => user.FullName)
                    .HasMaxLength(120);

                entity.Property(user => user.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(user => user.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<GameSave>(entity =>
            {
                entity.HasKey(gameSave => gameSave.Id);

                entity.Property(gameSave => gameSave.GameTitle)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(gameSave => gameSave.Console)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(gameSave => gameSave.Region)
                    .HasMaxLength(20);

                entity.Property(gameSave => gameSave.Description)
                    .HasMaxLength(500);

                entity.Property(gameSave => gameSave.OriginalFileName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(gameSave => gameSave.StoredFileName)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(gameSave => gameSave.StoragePath)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(gameSave => gameSave.FileExtension)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasOne(gameSave => gameSave.User)
                    .WithMany(user => user.GameSaves)
                    .HasForeignKey(gameSave => gameSave.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}