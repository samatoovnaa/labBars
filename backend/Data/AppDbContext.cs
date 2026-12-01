using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Incident> Incidents { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Явно указываем имена таблиц с большой буквы (как в pgAdmin)
        modelBuilder.Entity<Incident>().ToTable("Incidents");
        modelBuilder.Entity<Employee>().ToTable("Employees");
        modelBuilder.Entity<Category>().ToTable("Categories");

        // Настраиваем связи для инцидентов
        modelBuilder.Entity<Incident>(entity =>
        {
            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId);

            entity.HasOne(e => e.CreatedBy)
                  .WithMany()
                  .HasForeignKey(e => e.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Assignee)
                  .WithMany()
                  .HasForeignKey(e => e.AssigneeUserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
    }
}