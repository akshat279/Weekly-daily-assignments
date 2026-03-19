using Microsoft.AspNetCore.Mvc;

public class InventoryController : Controller
{
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop" },
        new Product { Id = 2, Name = "Mouse" }
    };

    public IActionResult Index()
    {
        return View(_products);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return View(product);
    }

    [HttpPost]
    public IActionResult Edit(Product updatedProduct)
    {
        var existingProduct = _products.FirstOrDefault(p => p.Id == updatedProduct.Id);
        if (existingProduct != null)
        {
            existingProduct.Name = updatedProduct.Name;
        }
        return RedirectToAction("Index");
    }
}