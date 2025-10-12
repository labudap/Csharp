using System.Text.Json;
using System.Text;

namespace Lab1.Services.ProductService
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var url = "";
            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                url = $"{categoryNormalizedName}";
            }

            url += $"?pageNo={pageNo}&pageSize=3";

            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Dish>>>();
            }
            return ResponseData<ListModel<Dish>>.Error($"Error: {response.StatusCode}");
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Dish>>();
            }
            return ResponseData<Dish>.Error($"Error: {response.StatusCode}");
        }

        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await _httpClient.PutAsync($"{id}", content);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _httpClient.DeleteAsync($"{id}");
        }

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("", content);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Dish>>();
            }
            return ResponseData<Dish>.Error($"Error: {response.StatusCode}");
        }
    }
}
