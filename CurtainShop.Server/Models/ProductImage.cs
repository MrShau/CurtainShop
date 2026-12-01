using System.ComponentModel.DataAnnotations;

namespace CurtainShop.Server.Models
{
    public class ProductImage
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Путь к изображению категории. Например: "images/categories/curtains.jpg"
        /// </summary>
        [Required]
        public string ImageUrl { get; set; }

        [Required]
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        public bool IsMain { get; set; } = false;

        public ProductImage()
        {
        }

        public ProductImage(string imageUrl, Guid productId, bool isMain = false)
        {
            ImageUrl = imageUrl;
            ProductId = productId;
            IsMain = isMain;
        }
    }
}
