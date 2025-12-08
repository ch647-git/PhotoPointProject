using Microsoft.EntityFrameworkCore;
using PhotoPoint.Data;

namespace PhotoPoint.Repositories
{
    public class OrderRepository:IProductRepository
    {
        private readonly PhotoContext _context;

        public OrderRepository(PhotoContext context)
        {
            _context = context;
        }
        public dynamic GetOrdersWithProducts()
        {
            var orderTags = context.Orders
                    .Include(x => x.ProductList)
                    .Select(a => new
                    {
                        a.Id,
                        Product = a.ProductList.Select(c => c.ProdName)
                    }).ToList();
            return orderTags;
        }
    }
}
