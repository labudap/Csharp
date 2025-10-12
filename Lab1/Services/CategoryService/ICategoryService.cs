using Menu.Domain.Entities;
using Menu.Domain.Models;

namespace Lab1.Services.CategoryService
{
    public interface ICategoryService
    {
        /// <summary> 
        /// Получение списка всех категорий 
        /// </summary> 
        /// <returns></returns> 
        public Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
