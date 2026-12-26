using StudentAPI.Models;
using System.Text.Json;
namespace StudentAPI.Services;

public class StudentService
{

    private readonly string filePath;
    private readonly object fileLock = new object();

    //constructor
    public StudentService(IWebHostEnvironment environment)
    {
        filePath = Path.Combine(
            environment.ContentRootPath,
            "Students.json"
        );
    }

    //read students
    private List<Student> ReadStudents()
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath,"[]");
        }

        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<List<Student>>(json)
        ?? new List<Student>();
    }

    //save student
    private void SaveStudents(List<Student> students)
    {
        string json = JsonSerializer.Serialize(
            students,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );

        File.WriteAllText(filePath, json);
    }

    //get all student
    public List<Student> GetStudents()
    {
        lock (fileLock)
        {
            return ReadStudents();
        }
    }

    //add student
    public Student AddStudent(Student student)
    {
        lock (fileLock)
        {
            List<Student> students = ReadStudents();

            if(students.Count == 0)
            {
                student.Id = 1;
            }
            else
            {
                student.Id = students.Max(s => s.Id) + 1;
            }

            students.Add(student);
            SaveStudents(students);
            return student;
        }
    }

    //update student
    public Student? UpdateStudent(int id, Student student)
    {
        lock (fileLock)
        {
            List<Student> students = ReadStudents();

            Student? existingStudent = students.Find(s => s.Id == id);

            if(existingStudent == null)
            {
                return null;
            }

            existingStudent.Name = student.Name;
            existingStudent.City = student.City;

            SaveStudents(students);
            return existingStudent;
        }
    }

    //delete student
    public bool DeleteStudent(int id)
    {
        lock (fileLock)
        {
            List<Student> students = ReadStudents();

            Student? student = students.Find(s => s.Id == id);

            if(student == null)
            {
                return false;
            }

            students.Remove(student);
            SaveStudents(students);

            return true;
        }
    }

    //get Student By Id
    public Student? GetStudentById(int id)
    {
        lock (fileLock)
        {
            List<Student> students = ReadStudents();

            Student? student = students.Find(s => s.Id == id);

            return student;
        }
    }
}