using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhotoPoint.Dto;
using PhotoPoint.Models;
using PhotoPoint.Services;

namespace PhotoPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        //public static List<Product> products = new List<Product>()
        //{
        //    new Product(){ProdName = "aaa" },
        //     new Product(){ProdName = "bbb" }

        //};
        private readonly ProductService _productService = new();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_productService.GetProducts());
        }
        [HttpPost]
        public IActionResult CreateBook([FromBody] CreateProductDto product)
        {
            try
            {
                int res = _productService.CreateProduct(product);
                return Ok(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine("failed CreateProduct", ex);
                return BadRequest("product not create");
            }

        }

        //[HttpGet("{prodName}")]
        //public IActionResult Get(string prodName)
        //{
        //    Product? product = products.Find(p => p.ProdName == prodName);
        //    if (product != null)
        //    {
        //        return Ok(product);
        //    }
        //    return BadRequest("product not found");
        //}
        [HttpGet]
        [Route("GetByCategory")]

        public IActionResult GetByCategory(Category category)
        {
            return Ok(_productService.GetProductsByCategory(category));
        }

        [HttpGet]
        [Route("GetNotDeleted")]

        public IActionResult GetNotDeledetProducts()
        {
            return Ok(_productService.GetNotDeledetProducts());
        }
        [HttpGet]
        [Route("GetWithCategory")]
        public IActionResult GetProductWithCategory()
        {
            return Ok(_productService.GetProductWithCategories());
        }


        //[HttpPost]
        //public IActionResult CreateProduct([FromBody] Product product)
        //{
        //    try
        //    {
        //        if (product.ProdName.Length != 0 && product.ProdName != null)
        //        {
        //            products.Add(product);
        //            return Ok(products);
        //        }
        //        else return BadRequest("prodName is requiered");
        //    }
        //    catch(Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
        //[HttpPut("{prodName}")]
        //public IActionResult updateProduct(string prodName, [FromBody] Product product)
        //{
        //    var p = products.Find(p => p.ProdName.Equals(prodName));
        //    if(p != null)
        //    {
        //        p.ProdName = product.ProdName;
        //        p.Size = product.Size;
        //        p.Image = product.Image;
        //        return Ok(products);
        //    }
        //    return BadRequest("product not found");
        //}
        //[HttpGet]
        //[Route("pages")]
        //public IActionResult GetPermitRequests([FromQuery] int page = 1, [FromQuery] int size = 5)
        //{
        //    var pageData = products
        //    .Skip((page - 1) * size)
        //    .Take(size)
        //    .ToList();

        //    var result = new
        //    {
        //        Data = pageData,
        //        CurrentPage = page,
        //        PageSize = size,
        //        TotalItems = products.Count
        //    };
        //    return Ok(result);
        //}
    }
}
