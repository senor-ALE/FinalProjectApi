using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantAPI.Data;
using RestaurantAPI.Models;

namespace RestaurantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DessertsController : ControllerBase
    {
        private readonly RestaurantContext _context;

        public DessertsController(RestaurantContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dessert>>> GetAll()
        {
            return await _context.Desserts.ToListAsync();
        }

        // FILTER
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Dessert>>> Filter(
            bool? hasChocolate,
            bool? hasNuts,
            bool? isColdDessert,
            bool? isCake)
        {
            var query = _context.Desserts.AsQueryable();

            if (hasChocolate.HasValue)
                query = query.Where(x => x.HasChocolate == hasChocolate);

            if (hasNuts.HasValue)
                query = query.Where(x => x.HasNuts == hasNuts);

            if (isColdDessert.HasValue)
                query = query.Where(x => x.IsColdDessert == isColdDessert);

            if (isCake.HasValue)
                query = query.Where(x => x.IsCake == isCake);

            return await query.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Dessert>> Create(Dessert dessert)
        {
            _context.Desserts.Add(dessert);
            await _context.SaveChangesAsync();
            return dessert;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Dessert dessert)
        {
            if (id != dessert.Id)
                return BadRequest();

            _context.Entry(dessert).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var dessert = await _context.Desserts.FindAsync(id);

            if (dessert == null)
                return NotFound();

            _context.Desserts.Remove(dessert);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}