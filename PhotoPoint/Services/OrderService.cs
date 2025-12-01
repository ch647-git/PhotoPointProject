using PhotoPoint.Models;
using PhotoPoint.Repositories;

namespace PhotoPoint.Services
{
    public class OrderService
    {


        public class OrderService
        {
            private readonly OrderRepository _repository = new();

            public dynamic GetOrdersWithProducts()
            {
                return _repository.GetOrdersWithProducts();
            }

            public int CreateOrder(Order order)
            {
                return _repository.CreateOrder(order);
            }

            public List<Order> GetAllOrders()
            {
                return _repository.GetAllOrders();
            }
        }
    }


}
