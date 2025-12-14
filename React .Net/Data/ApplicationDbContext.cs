using Microsoft.EntityFrameworkCore;
using React_.Net.Models;

namespace React_.Net.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentFolder> DocumentFolders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("client", "public");
            });

            modelBuilder.Entity<Document>(entity =>
            {
                entity.ToTable("document", "public");
            });

            modelBuilder.Entity<DocumentFolder>(entity =>
            {
                entity.ToTable("documentfolder", "public");
            });
        }
    }
}