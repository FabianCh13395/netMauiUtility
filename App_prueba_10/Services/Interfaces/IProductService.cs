using App_prueba_10.Models;

namespace App_prueba_10.Services.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetProductAsync();
}