using System.ComponentModel.DataAnnotations;

namespace App.Domain.Models
{
    public class Product
    {
        [Required]
        public int Id { get; set; }
        public string Name { get; set; }
        //public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
