using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.Helpers;

namespace TaskManagementSystem.Model
{
    public class TMScontext : DbContext
    {
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<TaskItem> TaskItems { get; set; }
        public virtual DbSet<Role> Roles { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder
                .UseSqlServer("Server=localhost;Database=TaskManagement;User Id=sa;Password=12345;Encrypt=False;"));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>()
                 .Property(t => t.Priority)
                 .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Title = "Admin" },
                new Role { Id = 2, Title = "User" }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Work" },
                new Category { Id = 2, Name = "Personal" },
                new Category { Id = 3, Name = "Study" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Admin", Email = "admin@gmail.com", Password = AppHelper.HashPassword("123456"), RoleId = 1 },
                new User { Id = 2, Name = "Customer", Email = "customer@gmail.com", Password = AppHelper.HashPassword("123456"), RoleId = 2 }
            );
        }
    }
}
