namespace Ecommerce.Domain.Entities
{
    public class CartItem
    {
        public int Id { get; set; } 

        public int CartId { get; set; }
        public int ProductId {  get; set; }

        public int Qty { get; set; }

        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public Product Product { get; set; }    
        public Cart Cart { get; set; }
    }
}
