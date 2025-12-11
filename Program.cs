using Microsoft.EntityFrameworkCore;
using TestDatabaseApp.Data;
using TestDatabaseApp.Models; // <-- add this

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();


// ⭐ TEST DATABASE INSERT + READ ⭐
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Insert test data
    db.Students.Add(new Student
    {
        Name = "Patil",
        Age = 22
    });

    db.SaveChanges();

    // Read test data
    var allStudents = db.Students.ToList();

    Console.WriteLine("----- TEST DATA FROM DATABASE -----");
    foreach (var s in allStudents)
    {
        Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Age: {s.Age}");
    }
    Console.WriteLine("-----------------------------------");
}


app.MapDefaultControllerRoute();

app.Run();
