using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductInventoryAPI.Model;
using ProductInventoryAPI.Services;

namespace ProductInventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {

       private readonly ProductService _service;

        public ProductController(ProductService service)

        {

            _service = service;

        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            await _service.AddProduct(product);
            return Ok();
        }


    }
}
