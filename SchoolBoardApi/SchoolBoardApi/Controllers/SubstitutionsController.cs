using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolBoardApi.Data;
using SchoolBoardApi.Models;

namespace SchoolBoardApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubstitutionsController : ControllerBase
    {
        private readonly SchoolDbContext _context;

        public SubstitutionsController(SchoolDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Substitution>>> GetSubstitutions()
        {
            var today = DateTime.Today;
            return await _context.Substitutions
                .Where(s => s.Date >= today)
                .OrderBy(s => s.Date).ThenBy(s => s.LessonNumber)
                .ToListAsync();
        }

        
        [HttpPost]
        public async Task<ActionResult<Substitution>> PostSubstitution(Substitution substitution)
        {
            // Цей код перевіряє, чи передав сайт правильний пароль (наприклад, "2026")
            if (!Request.Headers.TryGetValue("X-Admin-Password", out var password) || password != "2026")
            {
                return Unauthorized("Невірний пароль або немає доступу!");
            }
            _context.Substitutions.Add(substitution);
            await _context.SaveChangesAsync();

            return Ok(substitution);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSubstitution(int id, Substitution substitution)
        {
            // Цей код перевіряє, чи передав сайт правильний пароль (наприклад, "2026")
            if (!Request.Headers.TryGetValue("X-Admin-Password", out var password) || password != "2026")
            {
                return Unauthorized("Невірний пароль або немає доступу!");
            }
            if (id != substitution.Id)
            {
                return BadRequest(); 
            }

            _context.Entry(substitution).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubstitution(int id)
        {
            // Цей код перевіряє, чи передав сайт правильний пароль (наприклад, "2026")
            if (!Request.Headers.TryGetValue("X-Admin-Password", out var password) || password != "2026")
            {
                return Unauthorized("Невірний пароль або немає доступу!");
            }
            var substitution = await _context.Substitutions.FindAsync(id);
            if (substitution == null)
            {
                return NotFound();
            }

            _context.Substitutions.Remove(substitution);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}