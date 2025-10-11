using Microsoft.AspNetCore.Mvc;
using Lab1.Services.ProductService;
using Lab1.Services.CategoryService;
using System.Threading.Tasks;
using Menu.Domain.Models;

namespace Lab1.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            var categoryResponse = await _categoryService.GetCategoryListAsync();
            var categories = categoryResponse.Successfull ? categoryResponse.Data : new List<Menu.Domain.Entities.Category>();

            string currentCategoryName = "Все";
            if (!string.IsNullOrEmpty(category))
            {
                var currentCategory = categories.FirstOrDefault(c => c.NormalizedName == category);
                currentCategoryName = currentCategory?.Name ?? "Все";
            }

            ViewData["Categories"] = categories;
            ViewData["CurrentCategory"] = currentCategoryName;
            ViewData["CurrentCategoryNormalizedName"] = category;
            ViewData["CurrentPage"] = pageNo;

            var productResponse = await _productService.GetProductListAsync(category, pageNo);

            if (!productResponse.Successfull)
            {
                TempData["Error"] = productResponse.ErrorMessage;
                return View(new ListModel<Menu.Domain.Entities.Dish>());
            }

            return View(productResponse.Data);
        }
    }
}