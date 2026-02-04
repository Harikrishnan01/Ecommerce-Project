using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Application.DTO
{
    public class ProductDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Qty { get; set; }
        [Required]
        public string Category { get; set; } = string.Empty;

    }
}
