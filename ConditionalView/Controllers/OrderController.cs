using Microsoft.AspNetCore.Mvc;

public class OrderController : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Order order)
    {
        return RedirectToAction("Details", order);
    }

    [HttpGet]
    public IActionResult Details(Order order)
    {
        return View(order);
    }
}