using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Category : BaseEntity
    {
      
        public string Name { get; set; }
        public ICollection<Product> ?Products { get; set; }
    }
}
