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

        modelBuilder.Entity<Incident>().ToTable("Incidents");
        modelBuilder.Entity<Employee>().ToTable("Employees");
        modelBuilder.Entity<Category>().ToTable("Categories");

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Number)
                  .HasMaxLength(50)
                  .IsRequired();
            entity.Property(e => e.Title)
                  .HasMaxLength(200)
                  .IsRequired();
            entity.Property(e => e.Description)
                  .HasMaxLength(2000);
            entity.Property(e => e.Status)
                  .HasMaxLength(20)
                  .IsRequired();
            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql("NOW()")
                  .IsRequired();

            entity.HasIndex(e => e.Number).IsUnique();
            entity.HasIndex(e => e.Status);
            
            entity.ToTable(t => t.HasCheckConstraint(
                 "CK_Incidents_Status",
                 "\"Status\" IN ('New','InProgress','Closed','Cancelled')"));

            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedBy)
                  .WithMany()
                  .HasForeignKey(e => e.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Assignee)
                  .WithMany()
                  .HasForeignKey(e => e.AssigneeUserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name)
                  .HasMaxLength(100)
                  .IsRequired();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role)
                  .HasMaxLength(20)
                  .IsRequired();

            // ДОБАВЛЕНО: Уникальность логина (Username)
            entity.HasIndex(e => e.Username).IsUnique();

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Employees_Role",
                "\"Role\" IN ('Dispatcher','Engineer')"));
        });
    }
}