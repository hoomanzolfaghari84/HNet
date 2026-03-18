using HNet.FileStorage.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HNet.FileStorage.API.Infrastructure.Persistence
{
    public class FileDbContext : DbContext
    {
        public FileDbContext(DbContextOptions<FileDbContext> options) : base(options) { }

        public DbSet<FileMetadata> Files => Set<FileMetadata>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FileMetadata>()
                .ToTable("Files")
                .HasKey(f => f.Id);
        }
    }
}
