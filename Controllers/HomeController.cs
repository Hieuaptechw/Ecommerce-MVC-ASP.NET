using Microsoft.AspNetCore.Mvc;
using Ecommerce.Models;
using Ecommerce.Services;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly MongoDBService _mongoDBService;


        public HomeController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _mongoDBService.GetCategoriesAsync();
            var products = await _mongoDBService.GetProductsAsync();

            // Nhóm sản phẩm theo danh mục
            var model = categories.Select(c => new CategoryProductsViewModel
            {
                Category = c,
                Products = products.Where(p => p.CategoryId == c.CategoryId).ToList()
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> ProductDetail(string id)
        {
            var product = await _mongoDBService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Lấy thông tin category
            var categories = await _mongoDBService.GetCategoriesAsync();
            product.Category = categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);

            return View(product);
        }
    }
    public class CategoryProductsViewModel
    {
        public Category Category { get; set; }
        public List<Product> Products { get; set; }
    }
}
