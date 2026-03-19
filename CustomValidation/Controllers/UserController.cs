using Microsoft.AspNetCore.Mvc;

public class UserController : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(User user)
    {
        if (!string.IsNullOrEmpty(user.Username) && user.Username.ToLower().Contains("admin"))
        {
            ModelState.AddModelError("Username", "Username cannot contain 'admin'.");
        }

        if (string.IsNullOrEmpty(user.Password) || user.Password.Length < 8)
        {
            ModelState.AddModelError("Password", "Password must be at least 8 characters.");
        }

        if (ModelState.IsValid)
        {
            return Content("Registration Successful!");
        }

        return View(user);
    }
}