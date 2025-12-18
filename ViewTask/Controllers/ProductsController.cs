using Microsoft.AspNetCore.Mvc;
using ViewTask.Models;
using ViewTask.Services;

namespace ViewTask.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductService _service;

        public ProductsController(ProductService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            return View(new Product());
        }

        [HttpPost]
        public IActionResult Save(Product product)
        {
            if (!ModelState.IsValid)
                return View("Create", product);

            _service.Save(product);
            return RedirectToAction("Details", new { id = product.Id });
        }

        public IActionResult Details(int id)
        {
            var product = _service.GetById(id);
            if (product == null)
                return NotFound("The product does not exist");

            return View(product);
        }
    }
}
