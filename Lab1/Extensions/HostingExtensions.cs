using Lab1.Services.CategoryService;

namespace Lab1.Extensions
{
    public static class HostingExtensions
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IProductService, MemoryProductService>();
            builder.Services.AddScoped<ICategoryService, MemoryCategoryService>();
        }
    }
}
