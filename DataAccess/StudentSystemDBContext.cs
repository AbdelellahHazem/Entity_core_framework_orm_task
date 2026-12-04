using Entity_core_framework_orm_task.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity_core_framework_orm_task.DataAccess
{
    public class StudentSystemDBContext : DbContext
    {

        public DbSet<Student> Students { get; set; } 
        public DbSet<Course> Courses { get; set; } 
        public DbSet<Resource> Resources { get; set; } 
        public DbSet<Homework> HomeworkSubmissions { get; set; } 
        public DbSet<StudentCourse> StudentsCourses { get; set; }


        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; initial catalog = StudentSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
