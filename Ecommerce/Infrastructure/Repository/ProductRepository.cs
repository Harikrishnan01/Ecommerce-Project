using Ecommerce.Application.DTO;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.dbContext;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly EcommerceDbContext _ecommerceDbContext;
        public ProductRepository(EcommerceDbContext ecommerceDbContext)
        {
            _ecommerceDbContext = ecommerceDbContext;
        }

        public async Task<Product> AddProduct(ProductDto _product)
        {
            var product = new Product()
            {
                Title = _product.Title,
                Description = _product.Description,
                Price = _product.Price,
                Qty = _product.Qty,
                Category = _product.Category,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            var result = await _ecommerceDbContext.Products.AddAsync(product);
            await _ecommerceDbContext.SaveChangesAsync();
            return product;
        }

        public async Task<List<ProductDto>> GetAllProducts()
        {
            var result = await _ecommerceDbContext.Products.Select(x => new ProductDto
            {
                Title = x.Title,
                Description = x.Description,
                Price = x.Price,
                Qty = x.Qty,
                Category = x.Category

            }).ToListAsync();
            return result;
        }

        public async Task<ProductDto> GetProductById(int id)
        {
            var result = await _ecommerceDbContext.Products.Where(p => p.Id == id).Select(x => new ProductDto
            {
                Title = x.Title,
                Description = x.Description,
                Price = x.Price,
                Qty = x.Qty,
                Category = x.Category
            }).FirstOrDefaultAsync();
            return result;
        }
        public async Task<Product> UpdateProductById(int id, ProductDto product)
        {
            var result = await _ecommerceDbContext.Products.FindAsync(id);
            if (result == null)
            {
                throw new InvalidOperationException("Did not find");
            }
            result.Title = product.Title;
            result.Description = product.Description;
            result.Price = product.Price;
            result.Qty = product.Qty;
            result.Category = product.Category;

            await _ecommerceDbContext.SaveChangesAsync();

            return result;
        }
    }
}
