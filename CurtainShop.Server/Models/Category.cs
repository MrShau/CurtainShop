using System.ComponentModel.DataAnnotations;

namespace CurtainShop.Server.Models
{
    public class Category
    {
        [Required]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        /// <summary>
        /// Путь к изображению категории. Например: "images/categories/curtains.jpg"
        /// </summary>
        [Required]
        public string ImageUrl { get; set; }
        
        /// <summary>
        /// Идентификатор родительской категории. Если категория является корневой, то значение будет null.
        /// </summary>
        public Guid? ParentId { get; set; }
        public Category? Parent { get; set; }

        public List<Category> SubCategories { get; set; } = new List<Category>();
        public List<Property> Properties { get; set; } = new List<Property>();

        public bool IsDelete { get; set; } = false;

        public Category()
        {
        }

        public Category(string name, string imageUrl, Guid? parentId = null)
        {
            Name = name;
            ImageUrl = imageUrl;
            ParentId = parentId;
        }

        public bool Delete()
        {
            if (SubCategories.Any())
            {
                return false;
            }
            IsDelete = true;
            Name = $"Deleted_{Name}_{Id}";
            return true;
        }
    }
}
