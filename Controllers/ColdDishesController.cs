using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantAPI.Data;
using RestaurantAPI.Models;

namespace RestaurantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColdDishesController : ControllerBase
    {
        private readonly RestaurantContext _context;

        public ColdDishesController(RestaurantContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ColdDish>>> GetAll()
        {
            return await _context.ColdDishes.ToListAsync();
        }

        // FILTER
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<ColdDish>>> Filter(
            bool? hasWalnut,
            bool? hasCheese,
            bool? isVegetarian,
            bool? isSalad)
        {
            var query = _context.ColdDishes.AsQueryable();

            if (hasWalnut.HasValue)
                query = query.Where(x => x.HasWalnut == hasWalnut);

            if (hasCheese.HasValue)
                query = query.Where(x => x.HasCheese == hasCheese);

            if (isVegetarian.HasValue)
                query = query.Where(x => x.IsVegetarian == isVegetarian);

            if (isSalad.HasValue)
                query = query.Where(x => x.IsSalad == isSalad);

            return await query.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<ColdDish>> Create(ColdDish dish)
        {
            _context.ColdDishes.Add(dish);
            await _context.SaveChangesAsync();
            return dish;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ColdDish dish)
        {
            if (id != dish.Id)
                return BadRequest();

            _context.Entry(dish).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var dish = await _context.ColdDishes.FindAsync(id);

            if (dish == null)
                return NotFound();

            _context.ColdDishes.Remove(dish);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}