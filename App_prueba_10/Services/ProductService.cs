using System.Net.Http.Json;
using App_prueba_10.Models;
using App_prueba_10.Services.Interfaces;

namespace App_prueba_10.Services;

public class ProductService:IProductService
{
    private readonly HttpClient _httpClient;

    public ProductService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://fakestoreapi.com/");
    }

    public async Task<List<Product>> GetProductAsync()
    {
        var productos=await _httpClient.GetFromJsonAsync<List<Product>>("products");
        return productos?? [];
    }
}