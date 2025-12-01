using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhotoPoint.Models;
using PhotoPoint.Services;

namespace PhotoPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService = new();

        [HttpGet]
        [Route("GetWithProducts")]

        public IActionResult GetOrdersWithProducts()
        {
            return Ok(_orderService.GetOrdersWithProducts());
        }
    }
}
