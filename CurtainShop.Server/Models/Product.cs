using System.ComponentModel.DataAnnotations;

namespace CurtainShop.Server.Models
{
    public class Product
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Title { get; set; }


        /// <summary>
        /// Цена за метр
        /// </summary>
        [Required]
        public decimal Price { get; set; }

        [Required]
        [StringLength(4000)]
        public string Description { get; set; }
        
        public List<ProductImage> Images { get; set; } = new List<ProductImage>();
        public List<PropertyValue> PropertyValues { get; set; } = new List<PropertyValue>();

        public Product()
        {
        }

        public Product(string title, decimal price, string description)
        {
            Title = title;
            Price = price;
            Description = description;
        }
    }
}
