using Microsoft.EntityFrameworkCore;
using StudentCRUD.Models;

namespace StudentCRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.HasIndex(e => e.Email).IsUnique();
                
                // Seed data for testing
                entity.HasData(
                    new Student
                    {
                        Id = 1,
                        FirstName = "Juan",
                        LastName = "Pérez",
                        Email = "juan.perez@example.com",
                        Phone = "555-0001",
                        DateOfBirth = new DateTime(2000, 1, 15),
                        Major = "Ingeniería de Software",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Student
                    {
                        Id = 2,
                        FirstName = "María",
                        LastName = "García",
                        Email = "maria.garcia@example.com",
                        Phone = "555-0002",
                        DateOfBirth = new DateTime(1999, 8, 22),
                        Major = "Ciencias de la Computación",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Student
                    {
                        Id = 3,
                        FirstName = "Carlos",
                        LastName = "López",
                        Email = "carlos.lopez@example.com",
                        Phone = "555-0003",
                        DateOfBirth = new DateTime(2001, 3, 10),
                        Major = "Ingeniería de Sistemas",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                );
            });
        }
    }
}