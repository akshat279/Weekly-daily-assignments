using Microsoft.AspNetCore.Mvc;

public class ProductController : Controller
{
  
    private static List<Product> _products = new List<Product>();


    public IActionResult Index()
    {
        return View(_products);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.Id = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
          
        _products.Add(product);

        return RedirectToAction("Index");
    }
}