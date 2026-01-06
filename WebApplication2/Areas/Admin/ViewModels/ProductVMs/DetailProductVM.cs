namespace WebApplication2.Areas.Admin.ViewModels.ProductVMs
{
    public class DetailProductVM
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public List<string> Images { get; set; }
    }
}
