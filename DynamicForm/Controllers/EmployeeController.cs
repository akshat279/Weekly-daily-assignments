using Microsoft.AspNetCore.Mvc;

public class EmployeeController : Controller
{
    [HttpGet]
    public IActionResult CreateMultiple()
    {
        var emptyList = new List<Employee> { new Employee(), new Employee(), new Employee() };
        return View(emptyList);
    }

    [HttpPost]
    public IActionResult CreateMultiple(List<Employee> employees)
    {
        return View("DisplayEmployees", employees);
    }
}