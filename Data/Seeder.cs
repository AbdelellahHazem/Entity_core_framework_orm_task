// Data/Seeder.cs
using Entity_core_framework_orm_task.DataAccess;
using Entity_core_framework_orm_task.Models;
using Entity_core_framework_orm_task.DataAccess;
using Entity_core_framework_orm_task.Models;
using Entity_core_framework_orm_task.Models.Enums;

namespace P01_StudentSystem.Data
{
    public static class Seeder
    {
        public static void Seed(StudentSystemDBContext context)
        {
            
            if (context.Students.Any()) return;

           
            var students = new List<Student>
            {
                new Student { Name = "Ivan Petrov",  PhoneNumber = "0881234567", RegisteredOn = new DateTime(2024, 9, 1),  Birthday = new DateTime(2000, 5, 14) },
                new Student { Name = "Maria Georgieva", PhoneNumber = "0899876543", RegisteredOn = new DateTime(2024, 9, 3),  Birthday = new DateTime(1999, 11, 2) },
                new Student { Name = "Georgi Dimitrov", PhoneNumber = null,         RegisteredOn = new DateTime(2024, 10, 12), Birthday = null }
            };

            var courses = new List<Course>
            {
                new Course { Name = "C# Fundamentals", Description = "Basics of C# and .NET", StartDate = new DateTime(2025, 1, 10), EndDate = new DateTime(2025, 3, 10), Price = 250.00m },
                new Course { Name = "Entity Framework Core", Description = "Code First, migrations, LINQ", StartDate = new DateTime(2025, 3, 15), EndDate = new DateTime(2025, 5, 15), Price = 300.00m },
                new Course { Name = "ASP.NET Core", Description = null, StartDate = new DateTime(2025, 6, 1), EndDate = new DateTime(2025, 8, 1), Price = 350.00m }
            };

            context.Students.AddRange(students);
            context.Courses.AddRange(courses);
            context.SaveChanges();  

            context.StudentsCourses.AddRange(
                new StudentCourse { StudentId = students[0].StudentId, CourseId = courses[0].CourseId },
                new StudentCourse { StudentId = students[0].StudentId, CourseId = courses[1].CourseId },
                new StudentCourse { StudentId = students[1].StudentId, CourseId = courses[1].CourseId },
                new StudentCourse { StudentId = students[2].StudentId, CourseId = courses[2].CourseId }
            );

            
            context.Resources.AddRange(
                new Resource { Name = "Intro Video", Url = "https://example.com/csharp/intro.mp4", ResourceType = ResourceType.Video, CourseId = courses[0].CourseId },
                new Resource { Name = "Variables Slides", Url = "https://example.com/csharp/slides.pptx", ResourceType = ResourceType.Presentation, CourseId = courses[0].CourseId },
                new Resource { Name = "EF Cheat Sheet", Url = "https://example.com/ef/cheatsheet.pdf", ResourceType = ResourceType.Document, CourseId = courses[1].CourseId },
                new Resource { Name = "Starter Project", Url = "https://example.com/aspnet/starter.zip", ResourceType = ResourceType.Other, CourseId = courses[2].CourseId }
            );

            
            context.HomeworkSubmissions.AddRange(
                new Homework { Content = "https://files.example.com/ivan/hw1.zip", ContentType = ContentType.Zip, SubmissionTime = new DateTime(2025, 2, 1), StudentId = students[0].StudentId, CourseId = courses[0].CourseId },
                new Homework { Content = "https://files.example.com/ivan/hw2.pdf", ContentType = ContentType.Pdf, SubmissionTime = new DateTime(2025, 4, 2), StudentId = students[0].StudentId, CourseId = courses[1].CourseId },
                new Homework { Content = "https://files.example.com/maria/hw1.pdf", ContentType = ContentType.Pdf, SubmissionTime = new DateTime(2025, 4, 5), StudentId = students[1].StudentId, CourseId = courses[1].CourseId },
                new Homework { Content = "https://files.example.com/georgi/app.exe", ContentType = ContentType.Application, SubmissionTime = new DateTime(2025, 7, 1), StudentId = students[2].StudentId, CourseId = courses[2].CourseId }
            );

            context.SaveChanges();
        }
    }
}