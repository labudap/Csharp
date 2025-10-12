using Lab1.Services.CategoryService;

namespace Lab1.Services.ProductService
{
    public class MemoryProductService : IProductService
    {
        List<Dish> _dishes;
        List<Category> _categories;
        private readonly IConfiguration _configuration;

        public MemoryProductService(ICategoryService categoryService, IConfiguration configuration)
        {
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            SetupData();
            _configuration = configuration;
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

        public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var itemsPerPage = _configuration.GetValue<int>("ItemsPerPage", 3);

            var filteredDishes = _dishes;
            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                filteredDishes = _dishes
                    .Where(d => d.Category != null &&
                               d.Category.NormalizedName.Equals(categoryNormalizedName))
                    .ToList();
            }

            var totalCount = filteredDishes.Count;
            var totalPages = (int)Math.Ceiling(totalCount / (double)itemsPerPage);

            pageNo = Math.Max(1, Math.Min(pageNo, totalPages));

            var pagedDishes = filteredDishes
                .Skip((pageNo - 1) * itemsPerPage)
                .Take(itemsPerPage)
                .ToList();

            var listModel = new ListModel<Dish>
            {
                Items = pagedDishes,
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            var response = ResponseData<ListModel<Dish>>.Success(listModel);
            return Task.FromResult(response);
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
                new Dish {
                    Id = 1,
                    Name = "Суп-харчо",
                    Description = "Очень острый, невкусный",
                    Price = 200,
                    Image = "../Images/Суп.jpg",
                    Category = _categories.Find(c => c.NormalizedName.Equals("soups"))
                },
                new Dish {
                    Id = 2,
                    Name = "Борщ",
                    Description = "Много сала, без сметаны",
                    Price = 330,
                    Image = "../Images/Борщ.jpg",
                    Category = _categories.Find(c => c.NormalizedName.Equals("soups"))
                },
                new Dish {
                    Id = 3,
                    Name = "Оливье",
                    Description = "Классический салат",
                    Price = 280,
                    Image = "../Images/Оливье.jpg",
                    Category = _categories.Find(c => c.NormalizedName.Equals("salads"))
                },
                new Dish {
                    Id = 4,
                    Name = "Цезарь",
                    Description = "С курицей и сухариками",
                    Price = 350,
                    Image = "../Images/Цезарь.jpg",
                    Category = _categories.Find(c => c.NormalizedName.Equals("salads"))
                },
                new Dish {
                    Id = 5,
                    Name = "Стейк",
                    Description = "Говяжий стейк средней прожарки",
                    Price = 890,
                    Image = "../Images/Стейк.jpg",
                    Category = _categories.Find(c => c.NormalizedName.Equals("main-dishes"))
                },
                new Dish {
                    Id = 6,
                    Name = "Тирамису",
                    Description = "Итальянский десерт",
                    Price = 320,
                    Image = "../Images/Тирамису.jpg",
                    Category = _categories.Find(c => c.NormalizedName.Equals("desserts"))
                }
            };
        }
    }
}
