var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy =>
    policy.WithOrigins("http://localhost:5173")
          .AllowAnyHeader()
          .AllowAnyMethod());

List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "Ajay", City = "Pune" },
    new Student { Id = 2, Name = "Rahul", City = "Mumbai" },
    new Student { Id = 3, Name = "Rohan", City = "Nashik" }
};

app.MapGet("/students", () =>
{
    return students;
});

app.Run();