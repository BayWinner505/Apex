using Apex.Catering.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenusController : ControllerBase
    {
        private readonly BookingsDbContext _context;

        public MenusController(BookingsDbContext context)
        {
            _context = context;
        }

        // GET: api/Menus
        /// <summary>
        /// Retrieves all menus.
        /// </summary>
        /// <returns>An <see cref="ActionResult{T}"/> containing the menus.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Menu>>> GetMenus()
        {
            return await _context.Menus.ToListAsync();
        }

        // GET: api/Menus/5
        /// <summary>
        /// Gets a menu by its Id.
        /// </summary>
        /// <param name="id">The identifier of the menu.</param>
        /// <returns>The menu when found; otherwise, a not-found response.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Menu>> GetMenu(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu == null)
            {
                return NotFound();
            }

            return menu;
        }

        // PUT: api/Menus/5
        /// <summary>
        ///Update a menu item in the Menu Table.
        ///The item has to be esiiting in the table, otherwise it will throw an error.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="menu"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMenu(int id, Menu menu)
        {
            if (id != menu.Id)
            {
                return BadRequest();
            }

            _context.Entry(menu).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) when (!MenuExists(id))
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST: api/Menus
        /// <summary>
        /// Adding a new menu Item thoe the Menu table.
        /// It will add an item to the table and auto generate an Id for the new item.
        /// </summary>
        /// <param name="menu"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<Menu>> PostMenu(Menu menu)
        {
            _context.Menus.Add(menu);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMenu), new { id = menu.Id }, menu);
        }

        // DELETE: api/Menus/5
        /// <summary>
        /// This will delete a menu item from the menu table
        /// It will delete all Menus associated with the same Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu == null)
            {
                return NotFound();
            }

            _context.Menus.Remove(menu);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MenuExists(int id)
        {
            return _context.Menus.Any(e => e.Id == id);
        }
    }
}
