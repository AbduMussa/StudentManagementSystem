using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces;
using StudentManagement.Infrastructure.Context;
using StudentManagement.Infrastructure.Seeds;
using StudentManagement.Infrastructure.Services;
using System;

var builder = WebApplication.CreateBuilder(args);

// 1. Add MVC services
builder.Services.AddControllersWithViews();

// 2. Register our DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        "Server=(localdb)\\mssqllocaldb;" +
        "Database=StudentManagementDb;" +
        "Trusted_Connection=True;"
    )
);

// 3. Register our Service (this is Dependency Injection)
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// 4. Create DB + seed data on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    DataSeeder.Seed(context);
}

// Standard MVC middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Student}/{action=Index}/{id?}");

app.Run();