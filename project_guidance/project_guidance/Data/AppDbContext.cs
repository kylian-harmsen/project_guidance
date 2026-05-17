using Microsoft.EntityFrameworkCore;
using project_guidance.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_guidance.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Item> Items { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;" +
                "user=root;" +
                "password=;" +
                "database=Project_Guidance",
                ServerVersion.Parse("8.0.30")
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin"),
                    Email = "admin@example.com",
                    Birthdate = new DateTime(2000, 1, 1),
                    Role = "Admin"
                },

                new User
                {
                    Id = 2,
                    Username = "user1",
                    Password = BCrypt.Net.BCrypt.HashPassword("password1"),
                    Email = "user1@example.com",
                    Birthdate = new DateTime(2000, 1, 1),
                    Role = "User"
                },

                new User
                {
                    Id = 3,
                    Username = "user2",
                    Password = BCrypt.Net.BCrypt.HashPassword("password2"),
                    Email = "user2@example.com",
                    Birthdate = new DateTime(2000, 1, 1),
                    Role = "User"
                }
            );
            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 1, Name = "Item1", Price = 10.0m, Quantity = 100 },
                new Item { Id = 2, Name = "Item2", Price = 20.0m, Quantity = 200 },
                new Item { Id = 3, Name = "Item3", Price = 30.0m, Quantity = 300 }
            );
        }
    }
}
