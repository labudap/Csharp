using Menu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lab1.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            if (await context.Categories.AnyAsync()) return;

            var baseUrl = app.Configuration["ApiBaseUrl"] ?? "https://localhost:7002";

            var categories = new List<Category>
            {
                new Category {Name="Стартеры", NormalizedName="starters"},
                new Category {Name="Салаты", NormalizedName="salads"},
                new Category {Name="Супы", NormalizedName="soups"},
                new Category {Name="Основные блюда", NormalizedName="main-dishes"},
                new Category {Name="Напитки", NormalizedName="drinks"},
                new Category {Name="Десерты", NormalizedName="desserts"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var dishes = new List<Dish>
            {
                new() {
                    Name = "Суп-харчо",
                    Description = "Очень острый, невкусный",
                    Price = 350,
                    Image = $"{baseUrl}/images/soup.jpg",
                    ImageMimeType = "image/jpeg",
                    CategoryId = categories[2].Id
                },
                new() {
                    Name = "Борщ",
                    Description = "Много сала, без сметаны",
                    Price = 280,
                    Image = $"{baseUrl}/images/borshch.jpg",
                    ImageMimeType = "image/jpeg",
                    CategoryId = categories[2].Id
                },
                new() {
                    Name = "Цезарь",
                    Description = "Салат с курицей и соусом",
                    Price = 420,
                    Image = $"{baseUrl}/images/caesar.jpg",
                    ImageMimeType = "image/jpeg",
                    CategoryId = categories[1].Id
                }
            };

            await context.Dishes.AddRangeAsync(dishes);
            await context.SaveChangesAsync();
        }
    }
}
