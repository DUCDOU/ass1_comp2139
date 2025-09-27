using Microsoft.EntityFrameworkCore;
namespace assignment_1_comp2139_main.Data;

using assignment_1_comp2139_main.Models;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseEvent> PurchaseEvents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PurchaseEvent>().HasKey(pe => new { pe.PurchaseId, pe.EventId });

        modelBuilder.Entity<Category>().HasData(
          new Category { CategoryId = 1, Name = "Sport" },
          new Category { CategoryId = 2, Name = "Music" },
          new Category { CategoryId = 3, Name = "Technology" },
          new Category { CategoryId = 4, Name = "Food" },
          new Category { CategoryId = 5, Name = "Travel" },
          new Category { CategoryId = 6, Name = "Education" },
          new Category { CategoryId = 7, Name = "Health" },
          new Category { CategoryId = 8, Name = "Entertainment" },
          new Category { CategoryId = 9, Name = "Business" },
          new Category { CategoryId = 10, Name = "Other" }
        );
    }

}