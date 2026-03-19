using Microsoft.AspNetCore.Mvc;

public class EmployeeController : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Employee employee)
    {
        // Custom Validation Logic: Prevent future Joining Date
        if (employee.JoiningDate > DateTime.Now.Date)
        {
            ModelState.AddModelError("JoiningDate", "Joining Date cannot be in the future.");
        }

        // Check if all DataAnnotations and Custom validations pass
        if (ModelState.IsValid)
        {
            // If valid -> show Confirmation page (passing the model to view it)
            return View("Confirmation", employee);
        }

        // If validation fails -> return the view to show errors
        return View(employee);
    }
}