using Microsoft.AspNetCore.Mvc;
using RestaurantAPI.Models;
using RestaurantAPI.Services.Interfaces;

namespace RestaurantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService service;

        public ProductController(IProductService service)
        {
            this.service = service;
        }

        // GET ყველა პროდუქტის მისაღებად
        [HttpGet]
        public async Task<IEnumerable<Product>> Get()
        {
            return await service.GetAllProducts();
        }

        // GET პროდუქტი Id-ით
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await service.GetProductById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }


        // POST ახალი პროდუქტის დასამატებლად
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            if (product == null) return BadRequest();
            await service.AddProduct(product);
            return Ok(product);
        }

        // PUT პროდუქტის შესაცვლელად
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            if (product == null || id != product.Id) return BadRequest();
            var updated = await service.UpdateProduct(id, product);
            if (updated == null) return NotFound();
            return Ok(product);
        }

        // DELETE პროდუქტის წასაშლელად
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await service.DeleteProduct(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}