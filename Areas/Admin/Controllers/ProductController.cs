using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TKPM.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<dynamic>
            {
                new { Id = 1, Name = "Sản phẩm A", Price = 120000 },
                new { Id = 2, Name = "Sản phẩm B", Price = 250000 }
            };
            return View(products);
        }
    }
}
