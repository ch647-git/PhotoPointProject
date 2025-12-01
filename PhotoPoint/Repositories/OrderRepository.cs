using Microsoft.EntityFrameworkCore;
using PhotoPoint.Data;

namespace PhotoPoint.Repositories
{
    public class OrderRepository
    {
        PhotoContext context = PhotoContextFactory.CreateContext();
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
