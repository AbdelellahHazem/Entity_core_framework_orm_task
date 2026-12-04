// Program.cs
using Entity_core_framework_orm_task.DataAccess;
using Entity_core_framework_orm_task.Models;
using P01_StudentSystem.Data;
using P01_StudentSystem.Models;
using System.Globalization;

using var context = new StudentSystemContext();
context.Database.Migrate();
Seeder.Seed(context);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Add student");
    Console.WriteLine("2. Add course");
    Console.WriteLine("3. List students");
    Console.WriteLine("4. List courses");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    switch (Console.ReadLine())
    {
        case "1": AddStudent(context); break;
        case "2": AddCourse(context); break;
        case "3": ListStudents(context); break;
        case "4": ListCourses(context); break;
        case "0": return;
        default: Console.WriteLine("Invalid option."); break;
    }
}

static void AddStudent(StudentSystemContext context)
{
    Console.Write("Name: ");
    string name = Console.ReadLine()!.Trim();

    Console.Write("Phone (10 digits, optional): ");
    string? phone = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(phone)) phone = null;
    else if (phone.Length != 10)
    {
        Console.WriteLine("Phone must be exactly 10 characters.");
        return;
    }

    Console.Write("Birthday (yyyy-MM-dd, optional): ");
    string? birthdayText = Console.ReadLine();
    DateTime? birthday = null;
    if (!string.IsNullOrWhiteSpace(birthdayText))
    {
        if (!DateTime.TryParseExact(birthdayText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var b))
        {
            Console.WriteLine("Invalid date.");
            return;
        }
        birthday = b;
    }

    if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
    {
        Console.WriteLine("Name is required (max 100 characters).");
        return;
    }

    context.Students.Add(new Student
    {
        Name = name,
        PhoneNumber = phone,
        Birthday = birthday,
        RegisteredOn = DateTime.Now
    });
    context.SaveChanges();
    Console.WriteLine("Student saved.");
}

static void AddCourse(StudentSystemContext context)
{
    Console.Write("Name: ");
    string name = Console.ReadLine()!.Trim();

    Console.Write("Description (optional): ");
    string? description = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(description)) description = null;

    Console.Write("Start date (yyyy-MM-dd): ");
    bool startOk = DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start);

    Console.Write("End date (yyyy-MM-dd): ");
    bool endOk = DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end);

    Console.Write("Price: ");
    bool priceOk = decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out var price);

    if (string.IsNullOrWhiteSpace(name) || name.Length > 80 || !startOk || !endOk || !priceOk || end < start)
    {
        Console.WriteLine("Invalid input. Course not saved.");
        return;
    }

    context.Courses.Add(new Course
    {
        Name = name,
        Description = description,
        StartDate = start,
        EndDate = end,
        Price = price
    });
    context.SaveChanges();
    Console.WriteLine("Course saved.");
}

static void ListStudents(StudentSystemContext context)
{
    foreach (var s in context.Students.OrderBy(s => s.StudentId))
        Console.WriteLine($"{s.StudentId}. {s.Name} | {s.PhoneNumber ?? "-"} | registered {s.RegisteredOn:yyyy-MM-dd}");
}

static void ListCourses(StudentSystemContext context)
{
    foreach (var c in context.Courses.OrderBy(c => c.CourseId))
        Console.WriteLine($"{c.CourseId}. {c.Name} | {c.StartDate:yyyy-MM-dd} to {c.EndDate:yyyy-MM-dd} | {c.Price:F2}");
}