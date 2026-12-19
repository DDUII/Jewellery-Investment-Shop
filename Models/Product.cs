using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment.Models
{
    public class Product
    {
        public Product()
        {
            ProductOrders = new List<ProductOrder>();
        }
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }

        [DisplayName ("Image Name")]
        public string? Image { get; set; }

        [NotMapped]
        [DisplayName("Upload File")]

        public IFormFile Photo { get; set; }

        public List<ProductOrder> ProductOrders { get; set; } // Add this line



    }

}
