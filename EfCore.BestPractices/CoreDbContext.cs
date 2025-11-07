using EfCore.BestPractices.Entities;
using Microsoft.EntityFrameworkCore;

namespace EfCore.BestPractices;

public class CoreDbContext : DbContext
{
    public DbSet<Blog> Blogs { get; set; }
    public DbSet<Person> People { get; set; }
    public DbSet<Author> Authors { get; set; }

    public CoreDbContext(DbContextOptions<CoreDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Blog>(builder => {
            builder.HasKey(e => e.Id);
            builder.HasIndex(b => new { b.Url, b.Title });

            builder.HasOne(b => b.Author)
                .WithMany(a => a.Blogs)
                .HasForeignKey(b => b.AuthorId)
                .IsRequired();
        });
        
        modelBuilder.Entity<Person>(builder => {
            builder.UseTptMappingStrategy();
            builder.HasKey(e => e.Id);
        });
    }
}