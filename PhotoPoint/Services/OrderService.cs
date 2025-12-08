using PhotoPoint.Models;
using PhotoPoint.Repositories;

namespace PhotoPoint.Services
{
    public class OrderService
    {


        public class OrderService:IOrderService
        {
            private readonly IOrderRepository _repository;

            public OrderService(IOrderRepository repository)
            {
                _repository = repository;
            }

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
