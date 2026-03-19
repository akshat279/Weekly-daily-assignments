using Microsoft.AspNetCore.Mvc;

public class ProfileController : Controller
{
    [HttpGet]
    public IActionResult Setup()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Setup(Profile profile)
    {
        if (!ModelState.IsValid)
        {
            return View(profile);
        }

        return Content("Profile Setup Complete!");
    }
}