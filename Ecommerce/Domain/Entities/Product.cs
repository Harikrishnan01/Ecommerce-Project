namespace Ecommerce.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; } 
        public string Title {  get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty ;
        public decimal Price { get; set; } 
        public int Qty {  get; set; }
        public string Category { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
