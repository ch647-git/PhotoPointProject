using System.Drawing;

namespace PhotoPoint.Dto
{
    using Models;
    using System.Collections;

    public class GetProductDto
    {
        public string prodName { get; set; }
        public List<Size> size { get; set; }
    }
    public class GetProductWithCategoriesDto
    {
        public string prodName { get; set; }
        public List<string> categoryList { get; set; }
    }
    public class CreateProductDto
    {
        public string prodName { get; set; }

    }
}
