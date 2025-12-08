using PhotoPoint.Models;

namespace PhotoPoint.Services
{
    public interface IOrderService
    {

        dynamic GetOrdersWithProducts();
        int CreateOrder(Order order);
        List<Order> GetAllOrders();
    }
}
