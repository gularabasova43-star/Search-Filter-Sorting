using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Areas.Admin.ViewModels.CategoryVMs
{
    public class CreateCategoryVM
    {
        [Required(ErrorMessage = "Bos ola bilmez")]
        public string Name { get; set; }    
    }
}
