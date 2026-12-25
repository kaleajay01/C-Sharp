var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy =>
policy.WithOrigins("http://localhost:5173")
.AllowAnyMethod()
.AllowAnyHeader()
);

string name = "Ajay Kale";

app.MapGet("/api/name", () =>
{
    return name;
});

app.MapPut("/api/name/{newName}",(string newName) =>
{
    name = newName;
    return name;
});

List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "Ajay", City = "Pune" },
    new Student { Id = 2, Name = "Rahul", City = "Mumbai" },
    new Student { Id = 3, Name = "Amit", City = "Jalna" }
};

app.MapGet("/api/students",() =>
{
    return students;
});


app.Run();

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
}