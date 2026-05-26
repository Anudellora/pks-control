using System.Net.Http.Json;
using BlazorClient.Models;

namespace BlazorClient.Services
{
    public class ProductService
    {
        private readonly HttpClient _http;
        public ProductService(HttpClient http) => _http = http;

        public async Task<List<Product>> GetAllAsync()
            => await _http.GetFromJsonAsync<List<Product>>("api/products") ?? new();

        public Task<HttpResponseMessage> CreateAsync(Product product)
            => _http.PostAsJsonAsync("api/products", product);

        public Task<HttpResponseMessage> UpdateAsync(Product product)
            => _http.PutAsJsonAsync($"api/products/{product.Id}", product);

        public Task<HttpResponseMessage> DeleteAsync(int id)
            => _http.DeleteAsync($"api/products/{id}");
    }
}
