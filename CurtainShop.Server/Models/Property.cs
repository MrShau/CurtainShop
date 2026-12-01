using System.ComponentModel.DataAnnotations;

namespace CurtainShop.Server.Models
{
    public enum PropertyType
    {
        String,
        Number,
        Boolean,
        Color,
    }

    public class Property
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }

        [Required]
        public PropertyType Type { get; set; }

        public List<PropertyValue> PropertyValues { get; set; } = new List<PropertyValue>();

        public Property()
        {
        }

        public Property(string name, Guid categoryId, PropertyType type)
        {
            Name = name;
            CategoryId = categoryId;
            Type = type;
        }
    }

}
