using System.ComponentModel.DataAnnotations;

namespace Assignment.Models
{
    public class PointSystem
    {
        [Key]
        public string Email { get; set; }
        public int Points { get; set; }
        public string? Tier { get; set; }
        public string? Perks { get; set; }
    }
}
