
using PhotoPoint.Dto;
using PhotoPoint.Models;
using PhotoPoint.Repositories;

namespace PhotoPoint.Services
{
    public class ProductService
    {

        public class ProductService
        {
            private readonly ProductRepository _repository = new();

            public List<Product> GetProductsByCategory(Category category)
            {
                return _repository.GetProductsByCategory(category);
            }

            public int CreateProduct(CreateProductDto dto)
            {
                return _repository.CreateProduct(dto);
            }

            public List<Product> GetOrderedProduct()
            {
                return _repository.GetOrderedProduct();
            }

            public List<GetProductWithCategoriesDto> GetProductWithCategories()
            {
                return _repository.GetProductWithCategories();
            }

            public List<Product> GetNotDeletedProducts()
            {
                return _repository.GetNotDeletedProducts();
            }

            public Product SetProduct(Product product)
            {
                return _repository.AddProduct(product);
            }

            public List<GetProductDto> GetProducts()
            {
                return _repository.GetProducts();
            }
        }
    }



}
