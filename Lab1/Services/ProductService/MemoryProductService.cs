using Lab1.Services.CategoryService;

namespace Lab1.Services.ProductService
{
    public class MemoryProductService : IProductService
    {
        List<Dish> _dishes;
        List<Category> _categories;

        public MemoryProductService(ICategoryService categoryService)
        {
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            SetupData();
        }

        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var filteredDishes = _dishes;

            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                filteredDishes = _dishes.Where(d => d.Category?.NormalizedName == categoryNormalizedName).ToList();
            }

            var listModel = new ListModel<Dish>
            {
                Items = filteredDishes
            };

            var response = ResponseData<ListModel<Dish>>.Success(listModel);
            return response;
        }
        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        /// <summary> 
        /// Инициализация списков 
        /// </summary> 
        private void SetupData()
        {
            _dishes = new List<Dish>
            {
                new Dish {Id = 1, Name = "Суп-харчо",
                    Description = "Очень острый, невкусный",
                    Price = 200, Image = "../Images/Суп.jpg",
                    Category = _categories.Find(c=>c.NormalizedName.Equals("soups"))},
                new Dish { Id = 2, Name="Борщ",
                    Description = "Много сала, без сметаны",
                    Price = 330, Image="../Images/Борщ.jpg",
                    Category = _categories.Find(c=>c.NormalizedName.Equals("soups"))},
            };
        }
    }
}
