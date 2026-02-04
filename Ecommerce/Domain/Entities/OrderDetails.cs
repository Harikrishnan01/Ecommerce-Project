namespace Ecommerce.Domain.Entities
{
    public class OrderDetails
    {
        public int Id { get; set; }
        public int OrderNo { get; set; }
        public int CustomerNo { get; set; }

        public string Email { get; set; }
        public int Phone_no {  get; set; }

        public string Address { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
