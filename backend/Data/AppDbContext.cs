using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Incident> Incidents { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Category> Categories { get; set; }
    
    public DbSet<Status> Statuses { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Incident>().ToTable("Incidents");
        modelBuilder.Entity<Employee>().ToTable("Employees");
        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<Status>().ToTable("Statuses");
        modelBuilder.Entity<Role>().ToTable("Roles");

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code)
                  .HasMaxLength(50)
                  .IsRequired();
            entity.Property(e => e.NameRu)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.HasData(
                new Status { Id = 1, Code = "New", NameRu = "Новый", SortOrder = 1 },
                new Status { Id = 2, Code = "InProgress", NameRu = "В работе", SortOrder = 2 },
                new Status { Id = 3, Code = "Closed", NameRu = "Закрыт", SortOrder = 3 },
                new Status { Id = 4, Code = "Cancelled", NameRu = "Отменен", SortOrder = 4 }
            );
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code)
                  .HasMaxLength(50)
                  .IsRequired();
            entity.Property(e => e.NameRu)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.HasData(
                new Role { Id = 1, Code = "Dispatcher", NameRu = "Диспетчер", SortOrder = 1 },
                new Role { Id = 2, Code = "Engineer", NameRu = "Инженер", SortOrder = 2 }
            );
        });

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
            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql("NOW()")
                  .IsRequired();

            entity.HasIndex(e => e.Number).IsUnique();
            
            entity.HasOne(e => e.Status)
                  .WithMany()
                  .HasForeignKey(e => e.StatusId)
                  .OnDelete(DeleteBehavior.Restrict);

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
            
            entity.HasIndex(e => e.Username).IsUnique();

            entity.HasOne(e => e.Role)
                  .WithMany()
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}