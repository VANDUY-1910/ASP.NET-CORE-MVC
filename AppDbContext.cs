using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentMVC.Models;

namespace StudentMVC
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Student> Students { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    Name = "Pham Minh Tien1",
                    Age= 15

                },
                new Student
                {
                    StudentId = 2,
                    Name = "Pham Minh Tien2",
                    Age= 25

                },
                new Student
                {
                    StudentId = 3,
                    Name = "Pham Minh Tien3",
                    Age= 20

                },
                new Student
                {
                    StudentId = 4,
                    Name = "Pham Minh Tien4",
                    Age= 19

                },
                new Student
                {
                    StudentId = 5,
                    Name = "Pham Minh Tien5",
                    Age= 24

                }
            );
        }

    }
}