using Microsoft.EntityFrameworkCore;
using PhotoPoint.Data;
using PhotoPoint.Models;
namespace PhotoPoint.Repositories
{
    using Dto;
    using Microsoft.Data.SqlClient;

    public class ProductRepository
    {
        PhotoContext context = PhotoContextFactory.CreateContext();
        public List<GetProductDto> GetProducts()
        {
            return context.products.AsNoTracking()
              .Select(
                p=> new GetProductDto
                {
                    prodName = p.ProdName,
                    size = p.Size
                }
                ).ToList();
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
                new SqlParameter("@ProdName",product.prodName ),
                outputParam
             };


            context.Database.ExecuteSqlRaw(
            "EXEC AddProduct @ProdName, @NewProductId OUTPUT",
            parameters);

            // Get the output value
            int newProductId= (int)outputParam.Value;

            return newProductId;

        }
        public List<Product> GetProductsByCategory(Category category)
        {
            return context.products.Include(c => c.CategoryList)
                .Where(c => c.CategoryList.Contains(category))
                .ToList();
        }

        public List<Product> GetOrderedProduct()
        {
            return context.products.Select(p=>p).OrderBy( p=> p.ProdName).ToList();
        }

        public List<GetProductWithCategoriesDto> GetProductWithCategories()
        {
            var productTags = context.products
                    .Include(x => x.CategoryList).AsNoTracking()
                    .Select(a => new GetProductWithCategoriesDto
                    {
                        prodName = a.ProdName,
                        categoryList = a.CategoryList.Select(c => c.Name).ToList()
                    }).ToList();
            return productTags;
        }


        public dynamic GetNotDeledetProducts()
        {
            var productTags = context.products
                    .Select(a => a)
                    .Where(a => !a.IsDeleted)
                    .ToList();
            return productTags;
        }

        public Product AddProduct(Product product)
        {
            context.products.Add(product);
            return product;
        }

        public List<Product> GetProductWithAllCategories(Product? curProduct)
        {
            var product = context.products.First();
            context.Entry(product).Reference(c => c.CategoryList).Load();
            return GetProductWithAllCategories(product);
        }

        //public dynamic GetBookWithCategories()
        //{
        //    var bookTags = context.Books
        //            .Include(x => x.categories)
        //            .Select(a => new
        //            {
        //                a.name,
        //                Category = a.categories.Select(c => c.Name)
        //            }).ToList();


        //    return bookTags;

        //}

        //public Book CreateBook(Book book)
        //{

        //    context.Books.Add(book);
        //    context.SaveChanges();
        //    return book;
        //}
    }
}
