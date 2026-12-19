using System.ComponentModel.DataAnnotations;

namespace Assignment.Models
{
    public class ProductOrder
    {
        [Key]
        public int OrderID { get; set; }
        public string? ProdName { get; set; }
        public int? Quantity { get; set; }
        public string? Email { get; set; }
        public decimal Total_Price { get; set; }
        public string? Status { get; set; }
        public DateTime OrderDateTime { get; set; }

        public string? ReviewSubmitted { get; set; }
        public string? Review { get; set; }

        // Add this for star ratings
        public int? StarRating { get; set; }

        public int ProductID { get; set; }

        // Navigation property to Product
        public Product Product { get; set; }
    }
}
