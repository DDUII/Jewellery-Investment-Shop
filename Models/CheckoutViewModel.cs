namespace Assignment.Models
{
    public class CheckoutViewModel
    {
        public List<ProductOrder> CartItems { get; set; }
        public decimal TotalAmount { get; set; }
    }

}
