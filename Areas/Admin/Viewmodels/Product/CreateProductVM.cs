namespace Pronia.Areas.Admin.Viewmodels.Product
{
    public class CreateProductVM
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public List<int> TagIds { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
