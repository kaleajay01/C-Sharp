var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy =>
policy.WithOrigins("http://localhost:5173")
.AllowAnyMethod()
.AllowAnyHeader()
);

// string name = "Ajay Kale";

// app.MapGet("/api/name", () =>
// {
//     return name;
// });

// app.MapPut("/api/name/{newName}",(string newName) =>
// {
//     name = newName;
//     return name;
// });

List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "Ajay", City = "Pune" },
    new Student { Id = 2, Name = "Rahul", City = "Mumbai" },
    new Student { Id = 3, Name = "Amit", City = "Jalna" }
};

int nextId = 4;
//getAll Student
app.MapGet("/api/students",() =>
{
    return students;
});

//add student
//post API
app.MapPost("/api/students",(Student student) =>
{
    if(string.IsNullOrWhiteSpace(student.Name) ||
    string.IsNullOrWhiteSpace(student.City))
    {
        return Results.BadRequest("Name and City are required");
    }
    lock (student)
    {
        //automatically assign next available id
        student.Id = nextId++;
        //add a new student object to the existing list
        students.Add(student);
    }
    //return the aaded student with http status code
    return Results.Ok(student);
});

//Delete student by ID
app.MapDelete("/api/students/{id}", (int id) =>
{
    lock (students)
    {
        //find the student
        Student? student = students.Find(s => s.Id == id);

        //check student availability
        if(student == null)
        {
            return Results.NotFound("Student not found");
        }
        
        //remove student
        students.Remove(student);

        return Results.Ok("Student deleted succesfully");
    }
});

//Update Student Detail
app.MapPut("/api/students/{id}",(int id, Student student) =>
{
    lock (student)
    {

        //find the existing student
        Student? existingStudent = students.Find(s => s.Id == id);

        if(existingStudent == null)
        {
            return Results.NotFound("Student not Found");
        }

        if(string.IsNullOrWhiteSpace(student.Name) || string.IsNullOrWhiteSpace(student.City))
        {
            return Results.BadRequest("Name and City required");
        }
        
        //update student details
        existingStudent.Name = student.Name;
        existingStudent.City =student.City;

        return Results.Ok(existingStudent);
    }
});

app.Run();

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
}