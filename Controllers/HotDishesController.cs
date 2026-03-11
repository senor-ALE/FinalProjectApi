using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantAPI.Data;
using RestaurantAPI.Models;

namespace RestaurantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotDishesController : ControllerBase
    {
        private readonly RestaurantContext _context;

        public HotDishesController(RestaurantContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotDish>>> GetAll()
        {
            return await _context.HotDishes.ToListAsync();
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<HotDish>> GetById(int id)
        {
            var dish = await _context.HotDishes.FindAsync(id);

            if (dish == null)
                return NotFound();

            return dish;
        }

        // FILTER
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<HotDish>>> Filter(
            string? meatType,
            bool? isDough,
            bool? isSpicy,
            bool? isClayPot)
        {
            var query = _context.HotDishes.AsQueryable();

            if (!string.IsNullOrEmpty(meatType))
                query = query.Where(x => x.MeatType == meatType);

            if (isDough.HasValue)
                query = query.Where(x => x.IsDough == isDough);

            if (isSpicy.HasValue)
                query = query.Where(x => x.IsSpicy == isSpicy);

            if (isClayPot.HasValue)
                query = query.Where(x => x.IsClayPot == isClayPot);

            return await query.ToListAsync();
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<HotDish>> Create(HotDish dish)
        {
            _context.HotDishes.Add(dish);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dish.Id }, dish);
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, HotDish dish)
        {
            if (id != dish.Id)
                return BadRequest();

            _context.Entry(dish).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var dish = await _context.HotDishes.FindAsync(id);

            if (dish == null)
                return NotFound();

            _context.HotDishes.Remove(dish);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}