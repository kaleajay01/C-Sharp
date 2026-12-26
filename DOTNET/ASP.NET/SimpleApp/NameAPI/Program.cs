using StudentAPI.Models;
using StudentAPI.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

//register service
builder.Services.AddCors();

builder.Services.AddSingleton<StudentService>();

var app = builder.Build();

//cors configuration
app.UseCors(policy =>
policy.WithOrigins("http://localhost:5173")
.AllowAnyMethod()
.AllowAnyHeader()
);

//get all student
app.MapGet("/api/students",(StudentService service) =>
{
    return Results.Ok(service.GetStudents());
});

// POST Add Student
app.MapPost("/api/students",
    (Student student, StudentService service) =>
{
    if (string.IsNullOrWhiteSpace(student.Name) ||
        string.IsNullOrWhiteSpace(student.City))
    {
        return Results.BadRequest("Name and City are required");
    }

    Student result = service.AddStudent(student);

    return Results.Ok(result);
});

// PUT Update Student
app.MapPut("/api/students/{id}",
    (int id, Student student, StudentService service) =>
{
    if (string.IsNullOrWhiteSpace(student.Name) ||
        string.IsNullOrWhiteSpace(student.City))
    {
        return Results.BadRequest("Name and City are required");
    }

    Student? result = service.UpdateStudent(id, student);

    if (result == null)
    {
        return Results.NotFound("Student not found");
    }

    return Results.Ok(result);
});


// DELETE Student
app.MapDelete("/api/students/{id}",
    (int id, StudentService service) =>
{
    bool result = service.DeleteStudent(id);

    if (result == false)
    {
        return Results.NotFound("Student not found");
    }

    return Results.Ok("Student deleted successfully");
});

//get Student by ID
app.MapGet("/api/students/{id}",(int id, StudentService service) =>
{
    Student? student = service.GetStudentById(id);

    if(student == null)
    {
        return Results.NotFound("Student not found");
    }
    return Results.Ok(student);
});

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

// //Creates the complete path of the JSON file
// string filePath = Path.Combine(
//     app.Environment.ContentRootPath,
//     "Students.json"
// );

// object fileLock = new object();

// //read student 
// List<Student> readStudents()
// {
//     string json = File.ReadAllText(filePath);

//     return JsonSerializer.Deserialize<List<Student>>(json)
//     ?? new List<Student>();
// }

// //save student
// void SaveStudents(List<Student> students)
// {
//     string json = JsonSerializer.Serialize(
//         students,
//         //save data proper format
//         new JsonSerializerOptions
//         {
//             WriteIndented = true
//         }
//     );

//     File.WriteAllText(filePath, json);
// }

// List<Student> students = new List<Student>()
// {
//     new Student { Id = 1, Name = "Ajay", City = "Pune" },
//     new Student { Id = 2, Name = "Rahul", City = "Mumbai" },
//     new Student { Id = 3, Name = "Amit", City = "Jalna" }
// };

// int nextId = 4;

// //getAll Student
// app.MapGet("/api/students",() =>
// {
//     lock (fileLock)
//     {
//         return readStudents();
//     }
// });

// //add student
// app.MapPost("/api/students",(Student student) =>
// {
//     lock (fileLock)
//     {
//         if(string.IsNullOrWhiteSpace(student.Name) ||
//         string.IsNullOrWhiteSpace(student.City))
//         {
//             return Results.BadRequest("Name and City are required");
//         }
//         List<Student> students = readStudents();
//         if(students.Count == 0)
//         {
//             student.Id = 1;
//         }
//         else
//         {
//             student.Id = students.Max( s => s.Id) + 1;
//         }

//         students.Add(student);
//         SaveStudents(students);
//         return Results.Ok(student);
//     }
// });

// //Update the student
// app.MapPut("/api/students/{id}",(int id, Student student) =>
// {
//     lock (fileLock)
//     {

//         List<Student> students = readStudents();

//         //find the existing student
//         Student? existingStudent = students.Find(s => s.Id == id);

//         if(existingStudent == null)
//         {
//             return Results.NotFound("Student not Found");
//         }

//         if(string.IsNullOrWhiteSpace(student.Name) || string.IsNullOrWhiteSpace(student.City))
//         {
//             return Results.BadRequest("Name and City required");
//         }
        
//         //update student details
//         existingStudent.Name = student.Name;
//         existingStudent.City =student.City;

//         SaveStudents(students);

//         return Results.Ok(existingStudent);
//     }
// });

// //delete student
// app.MapDelete("/api/students/{id}", (int id) =>
// {
//     lock (fileLock)
//     {
//         List<Student> students = readStudents();
//         //find the student
//         Student? student = students.Find(s => s.Id == id);

//         //check student availability
//         if(student == null)
//         {
//             return Results.NotFound("Student not found");
//         }
        
//         //remove student
//         students.Remove(student);
//         SaveStudents(students);

//         return Results.Ok("Student deleted succesfully");
//     }
// });


//add student
//post API
// app.MapPost("/api/students",(Student student) =>
// {
//     if(string.IsNullOrWhiteSpace(student.Name) ||
//     string.IsNullOrWhiteSpace(student.City))
//     {
//         return Results.BadRequest("Name and City are required");
//     }
//     lock (student)
//     {
//         //automatically assign next available id
//         student.Id = nextId++;
//         //add a new student object to the existing list
//         students.Add(student);
//     }
//     //return the aaded student with http status code
//     return Results.Ok(student);
// });

// //Delete student by ID
// app.MapDelete("/api/students/{id}", (int id) =>
// {
//     lock (students)
//     {
//         //find the student
//         Student? student = students.Find(s => s.Id == id);

//         //check student availability
//         if(student == null)
//         {
//             return Results.NotFound("Student not found");
//         }
        
//         //remove student
//         students.Remove(student);

//         return Results.Ok("Student deleted succesfully");
//     }
// });

// //Update Student Detail
// app.MapPut("/api/students/{id}",(int id, Student student) =>
// {
//     lock (student)
//     {

//         //find the existing student
//         Student? existingStudent = students.Find(s => s.Id == id);

//         if(existingStudent == null)
//         {
//             return Results.NotFound("Student not Found");
//         }

//         if(string.IsNullOrWhiteSpace(student.Name) || string.IsNullOrWhiteSpace(student.City))
//         {
//             return Results.BadRequest("Name and City required");
//         }
        
//         //update student details
//         existingStudent.Name = student.Name;
//         existingStudent.City =student.City;

//         return Results.Ok(existingStudent);
//     }
// });

app.Run();