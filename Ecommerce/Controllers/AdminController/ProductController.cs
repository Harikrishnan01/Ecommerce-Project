using Ecommerce.Application.DTO;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.dbContext;
using Ecommerce.Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers.AdminController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly EcommerceDbContext _ecommerceDbContext;
        private readonly IProductRepository _productRepository;
        public ProductController(EcommerceDbContext ecommerceDbContext, IProductRepository productRepository)
        {
            _ecommerceDbContext = ecommerceDbContext;
            _productRepository = productRepository;
        }
        [HttpPost("admin/AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] ProductDto _product)
        {
            var checkDuplicate = await _ecommerceDbContext.Products.AnyAsync(x => x.Title == _product.Title);
            if (checkDuplicate != null)
            {
                return NotFound("Duplication");
            }

            var product = await _productRepository.AddProduct(_product);
            return Ok(product);
        }
        [HttpGet("admin/GetAllProducts")]
        public async Task<ActionResult<List<Product>>> GetAllProduct()
        {
            var result = await _productRepository.GetAllProducts();
            return Ok(result);
        }
        [HttpGet("admin/GetProductsById")]
        public async Task<IActionResult> GetProductsById(int id)
        {
            var result = await _productRepository.GetProductById(id);
            if (result == null)
            {
                return NotFound("No Entries");
            }
            return Ok(result);
        }
        [HttpPut("admin/UpdateProductById")]
        public async Task<IActionResult> UpdateProductById(int id, ProductDto product)
        {
            try
            {
                var result = await _productRepository.UpdateProductById(id, product);
                if (result == null)
                    return NotFound("Product Not Found");

                var final = new ProductDto
                {
                    Title = result.Title,
                    Description = result.Description,
                    Price = result.Price,
                    Qty = result.Qty,
                    Category = result.Category
                };
                return Ok(final);
            }
            
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

           

        //[HttpGet("admin/ViewOrders")]
        //public async Task<ActionResult<List<OrderDetails>>> ViewOrders()
        //{
        //    var view = await _ecommerceDbContext.OrderDetails.Select(x => new OrderDto 
        //    {
        //        OrderNo = x.OrderNo,
        //        CustomerNo = x.CustomerNo,
        //        Email= x.Email,
        //        Phone_no = x.Phone_no,
        //        Address = x.Address,
        //        Amount = x.Amount
        //    }).ToListAsync();


        //    return Ok(view);
        //}
    }
}
