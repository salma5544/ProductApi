using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComponentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComponentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComponentDto>>> GetComponents()
        {
            var components = await _context.Components
                .Select(c => new ComponentDto { Id = c.Id, Name = c.Name, Quantity = c.Quantity })
                .ToListAsync();
            return Ok(components);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ComponentDto>> GetComponent(int id)
        {
            var c = await _context.Components.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(new ComponentDto { Id = c.Id, Name = c.Name, Quantity = c.Quantity });
        }

        [HttpPost]
        public async Task<ActionResult<ComponentDto>> CreateComponent(ComponentDto dto)
        {
            var component = new Component { Name = dto.Name, Quantity = dto.Quantity };
            _context.Components.Add(component);
            await _context.SaveChangesAsync();

            dto.Id = component.Id;
            return CreatedAtAction(nameof(GetComponent), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComponent(int id, ComponentDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var component = await _context.Components.FindAsync(id);
            if (component == null) return NotFound();

            component.Name = dto.Name;
            component.Quantity = dto.Quantity;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComponent(int id)
        {
            var component = await _context.Components.FindAsync(id);
            if (component == null) return NotFound();

            _context.Components.Remove(component);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}