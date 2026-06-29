using AileEgitim2.Domain.Abstractions;
using AileEgitim2.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AileEgitim2.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(f => f.CategoryId);
        
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreateAt = DateTimeOffset.Now;
                    entry.Entity.IsDeleted = false;
                    break;
                
                case EntityState.Modified:
                    entry.Entity.UpdateAt = DateTimeOffset.Now;
                    break;
                
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTimeOffset.Now;
                    break;
            }
        }
        
        return base.SaveChangesAsync(cancellationToken);
    }
}