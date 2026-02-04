using Ecommerce.Application.DTO;
using Ecommerce.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> AddProduct(ProductDto product);
        Task<List<ProductDto>> GetAllProducts();

        Task<ProductDto> GetProductById(int id);
        Task<Product> UpdateProductById(int id , ProductDto product);
    }
}
