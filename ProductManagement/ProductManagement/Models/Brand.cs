using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Models
{
    public class Brand
    {
        [Key]
        public int BrandId { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }

        public ICollection<Category>? Categories { get; set; } = new List<Category>();
    }
}
