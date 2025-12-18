using System.ComponentModel.DataAnnotations;

namespace ViewTask.Models
{
    public enum ProductType
    {
        Toy,
        Technique,
        Clothes,
        Transport
    }

    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public ProductType Type { get; set; }
    }
}
