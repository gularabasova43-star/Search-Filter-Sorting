using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Areas.Admin.ViewModels.SliderVMs
{
    public class CreateSliderVM
    {
        [Required(ErrorMessage = "Bos ola bilmez")]

        public IEnumerable<IFormFile> Photos { get; set; }
    }
}
