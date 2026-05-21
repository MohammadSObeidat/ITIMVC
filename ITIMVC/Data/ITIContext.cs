using ITIMVC.Configurations;
using ITIMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Data
{
    public class ITIContext : IdentityDbContext<ApplicationUser> // DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public ITIContext(DbContextOptions<ITIContext> options)
            : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=localhost; Database=ITIMVC; Integrated Security=True; TrustServerCertificate=True");

        //    base.OnConfiguring(optionsBuilder);
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /*
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("Departments");

                entity.Property(d => d.Name)
                      .IsRequired()
                      .HasMaxLength(50);
            });
            */

            /*
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");

                entity.Property(e => e.FirstName)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.LastName)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.Salary)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Department)
                      .WithMany(d => d.Employees)
                      .HasForeignKey(e => e.DepartmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            */

            new DepartmentConfiguration().Configure(modelBuilder.Entity<Department>());

            new EmployeeConfiguration().Configure(modelBuilder.Entity<Employee>());

            base.OnModelCreating(modelBuilder);
        }
    }
}
