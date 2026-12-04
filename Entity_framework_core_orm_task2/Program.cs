using Entity_framework_core_orm_task2.DataAccess;
using Microsoft.EntityFrameworkCore;

using var context = new SalesDBContext();

context.Database.Migrate();   // applies the migrations (don't use EnsureCreated)
Seeder.Seed(context);

Console.WriteLine("Database seeded successfully.");