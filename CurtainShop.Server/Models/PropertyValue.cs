using System.ComponentModel.DataAnnotations;

namespace CurtainShop.Server.Models
{
    public class PropertyValue
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PropertyId { get; set; }
        public Property Property { get; set; }

        [Required]
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public string Value { get; set; }

        public PropertyValue()
        {
        }

        public PropertyValue(Guid propertyId, Guid productId, string value)
        {
            PropertyId = propertyId;
            ProductId = productId;
            Value = value;
        }
    }
}
