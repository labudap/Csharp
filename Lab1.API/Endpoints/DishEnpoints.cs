using Lab1.API.Data;
using Menu.Domain.Entities;
using Menu.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab1.API.Endpoints
{
    public static class DishEndpoints
    {
        public static void MapDishEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/api/dishes").WithTags(nameof(Dish));

            group.MapGet("/{category?}", async (
                AppDbContext db,
                string? category = null,
                int pageNo = 1,
                int pageSize = 3) =>
            {
                const int maxPageSize = 20;
                pageSize = pageSize > maxPageSize ? maxPageSize : pageSize;
                pageSize = pageSize <= 0 ? 3 : pageSize;

                var query = db.Dishes.Include(d => d.Category).AsQueryable();

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(d => d.Category != null &&
                        d.Category.NormalizedName.Equals(category));
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                pageNo = pageNo < 1 ? 1 : pageNo;
                pageNo = pageNo > totalPages ? totalPages : pageNo;

                var items = await query
                    .OrderBy(d => d.Id)
                    .Skip((pageNo - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var listModel = new ListModel<Dish>
                {
                    Items = items,
                    CurrentPage = pageNo,
                    TotalPages = totalPages
                };

                return ResponseData<ListModel<Dish>>.Success(listModel);
            })
            .WithName("GetDishes")
            .WithOpenApi();

            group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
            {
                return await db.Dishes.Include(d => d.Category)
                    .FirstOrDefaultAsync(d => d.Id == id)
                    is Dish dish
                        ? Results.Ok(ResponseData<Dish>.Success(dish))
                        : Results.NotFound(ResponseData<Dish>.Error("Dish not found"));
            })
            .WithName("GetDishById")
            .WithOpenApi();

            group.MapPut("/{id:int}", async (int id, Dish dish, AppDbContext db) =>
            {
                var found = await db.Dishes.FindAsync(id);
                if (found == null)
                    return Results.NotFound(ResponseData<Dish>.Error("Dish not found"));

                found.Name = dish.Name;
                found.Description = dish.Description;
                found.Price = dish.Price;
                found.CategoryId = dish.CategoryId;
                found.Image = dish.Image;
                found.ImageMimeType = dish.ImageMimeType;

                await db.SaveChangesAsync();
                return Results.Ok(ResponseData<Dish>.Success(found));
            })
            .WithName("UpdateDish")
            .WithOpenApi();

            group.MapPost("/", async (Dish dish, AppDbContext db) =>
            {
                db.Dishes.Add(dish);
                await db.SaveChangesAsync();
                return Results.Created($"/api/dishes/{dish.Id}",
                    ResponseData<Dish>.Success(dish));
            })
            .WithName("CreateDish")
            .WithOpenApi();

            group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
            {
                if (await db.Dishes.FindAsync(id) is Dish dish)
                {
                    db.Dishes.Remove(dish);
                    await db.SaveChangesAsync();
                    return Results.Ok(ResponseData<Dish>.Success(dish));
                }
                return Results.NotFound(ResponseData<Dish>.Error("Dish not found"));
            })
            .WithName("DeleteDish")
            .WithOpenApi();
        }
    }
}