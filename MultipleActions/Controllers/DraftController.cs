using Microsoft.AspNetCore.Mvc;

public class DraftController : Controller
{
    private static List<Draft> _savedDrafts = new List<Draft>();

    [HttpGet]
    public IActionResult Editor()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Editor(Draft draft, string action)
    {
        if (action == "preview")
        {
            return View("Preview", draft);
        }

        if (action == "save")
        {
            _savedDrafts.Add(draft);
            return Content("Draft Saved to Static List!");
        }

        return View(draft);
    }
}