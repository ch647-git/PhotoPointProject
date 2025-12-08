using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using PhotoPoint.Data;
using PhotoPoint.Dto;
using PhotoPoint.Models;

namespace PhotoPoint.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly PhotoContext _context;

        public ProductRepository(PhotoContext context)
        {
            _context = context;
        }

        public List<GetProductDto> GetProducts()
        {
            return _context.Products
                .AsNoTracking()
                .Select(p => new GetProductDto
                {
                    prodName = p.ProdName,
                    size = p.Size
                })
                .ToList();
        }

        public int CreateProduct(CreateProductDto product)
        {
            var outputParam = new SqlParameter
            {
                ParameterName = "@NewProductId",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            var parameters = new[]
            {
                new SqlParameter("@ProdName", product.prodName),
                outputParam
            };

            _context.Database.ExecuteSqlRaw(
                "EXEC AddProduct @ProdName, @NewProductId OUTPUT",
                parameters);

            return (int)outputParam.Value;
        }

        public List<Product> GetProductsByCategory(Category category)
        {
            return _context.Products
                .Include(c => c.CategoryList)
                .Where(c => c.CategoryList.Contains(category))
                .ToList();
        }

        public List<Product> GetOrderedProduct()
        {
            return _context.Products
                .OrderBy(p => p.ProdName)
                .ToList();
        }

        public List<GetProductWithCategoriesDto> GetProductWithCategories()
        {
            return _context.Products
                .Include(x => x.CategoryList)
                .AsNoTracking()
                .Select(a => new GetProductWithCategoriesDto
                {
                    prodName = a.ProdName,
                    categoryList = a.CategoryList.Select(c => c.Name).ToList()
                })
                .ToList();
        }

        public dynamic GetNotDeledetProducts()
        {
            return _context.Products
                .Where(a => !a.IsDeleted)
                .ToList();
        }

        public Product AddProduct(Product product)
        {
            _context.Products.Add(product);
            return product;
        }

        public List<Product> GetProductWithAllCategories(Product? curProduct)
        {
            var product = _context.Products
                .Include(p => p.CategoryList)
                .First();

            return new List<Product> { product };
        }
    }
}
