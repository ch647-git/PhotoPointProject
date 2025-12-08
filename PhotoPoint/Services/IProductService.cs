using PhotoPoint.Dto;
using PhotoPoint.Models;

namespace PhotoPoint.Services
{
    public interface IProductService
    {
        List<GetProductDto> GetProducts();
        int CreateProduct(CreateProductDto dto);
        List<Product> GetProductsByCategory(Category category);
        List<Product> GetOrderedProduct();
        List<GetProductWithCategoriesDto> GetProductWithCategories();
        List<Product> GetNotDeletedProducts();
        Product SetProduct(Product product);
    }
}
