using PhotoPoint.Dto;
using PhotoPoint.Models;
using System.Collections.Generic;

namespace PhotoPoint.Repositories
{
    public interface IProductRepository
    {
        List<GetProductDto> GetProducts();
        int CreateProduct(CreateProductDto product);
        List<Product> GetProductsByCategory(Category category);
        List<Product> GetOrderedProduct();
        List<GetProductWithCategoriesDto> GetProductWithCategories();
        dynamic GetNotDeledetProducts();
        Product AddProduct(Product product);
        List<Product> GetProductWithAllCategories(Product? curProduct);
    }
}
