using Microsoft.AspNetCore.Mvc;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }
}

public class StudentController : Controller
{
    private static List<Student> _students = new List<Student>
    {
        new Student { Id = 1, Name = "Alice", Course = "Computer Science" },
        new Student { Id = 2, Name = "Bob", Course = "Mathematics" }
    };

    public IActionResult Index()
    {
        return View(_students);
    }

    // Load data into form using route parameter (id)
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    // Update the record
    [HttpPost]
    public IActionResult Edit(Student student)
    {
        var existingStudent = _students.FirstOrDefault(s => s.Id == student.Id);
        if (existingStudent != null)
        {
            // Update properties
            existingStudent.Name = student.Name;
            existingStudent.Course = student.Course;
        }
        
        // Redirect to list
        return RedirectToAction("Index");
    }
}