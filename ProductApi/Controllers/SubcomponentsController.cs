using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi.DTOs;
using ProductApi.Models;
using System.Drawing;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubcomponentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubcomponentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubcomponentDto>>> GetSubcomponents()
        {
            var subs = await _context.SubComponents
                .Select(sc => new SubcomponentDto
                {
                    Id = sc.Id,
                    Name = sc.Name,
                    Material = sc.Material,
                    CustomNotes = sc.CustomNotes,
                    Count = sc.Count,
                    TotalQuantity = sc.TotalQuantity,
                    DetailSize = new SizeDetail
                    {
                        Length = sc.DetailSize.Length,
                        Width = sc.DetailSize.Width,
                        Thickness = sc.DetailSize.Thickness
                    },
                    CuttingSize = new SizeDetail
                    {
                        Length = sc.CuttingSize.Length,
                        Width = sc.CuttingSize.Width,
                        Thickness = sc.CuttingSize.Thickness
                    },
                    FinalSize = new SizeDetail
                    {
                        Length = sc.FinalSize.Length,
                        Width = sc.FinalSize.Width,
                        Thickness = sc.FinalSize.Thickness
                    },
                    VeneerLayer = new VeneerLayer
                    {
                        Inner = sc.VeneerLayer.Inner,
                        Outer = sc.VeneerLayer.Outer
                    },
                    ComponentId = sc.ComponentId
                })
                .ToListAsync();

            return Ok(subs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubcomponentDto>> GetSubcomponent(int id)
        {
            var sc = await _context.SubComponents.FindAsync(id);
            if (sc == null) return NotFound();

            var dto = new SubcomponentDto
            {
                Id = sc.Id,
                Name = sc.Name,
                Material = sc.Material,
                CustomNotes = sc.CustomNotes,
                Count = sc.Count,
                TotalQuantity = sc.TotalQuantity,
                DetailSize = new SizeDetail
                {
                    Length = sc.DetailSize.Length,
                    Width = sc.DetailSize.Width,
                    Thickness = sc.DetailSize.Thickness
                },
                CuttingSize = new SizeDetail
                {
                    Length = sc.CuttingSize.Length,
                    Width = sc.CuttingSize.Width,
                    Thickness = sc.CuttingSize.Thickness
                },
                FinalSize = new SizeDetail
                {
                    Length = sc.FinalSize.Length,
                    Width = sc.FinalSize.Width,
                    Thickness = sc.FinalSize.Thickness
                },
                VeneerLayer = new VeneerLayer
                {
                    Inner = sc.VeneerLayer.Inner,
                    Outer = sc.VeneerLayer.Outer
                },
                ComponentId = sc.ComponentId
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<SubcomponentDto>> CreateSubcomponent(SubcomponentDto dto)
        {
            var sub = new SubComponent
            {
                Name = dto.Name,
                Material = dto.Material,
                CustomNotes = dto.CustomNotes,
                Count = dto.Count,
                TotalQuantity = dto.TotalQuantity,
                DetailSize = new SizeDetail
                {
                    Length = dto.DetailSize.Length,
                    Width = dto.DetailSize.Width,
                    Thickness = dto.DetailSize.Thickness
                },
                CuttingSize = new SizeDetail
                {
                    Length = dto.CuttingSize.Length,
                    Width = dto.CuttingSize.Width,
                    Thickness = dto.CuttingSize.Thickness
                },
                FinalSize = new SizeDetail
                {
                    Length = dto.FinalSize.Length,
                    Width = dto.FinalSize.Width,
                    Thickness = dto.FinalSize.Thickness
                },
                VeneerLayer = new VeneerLayer
                {
                    Inner = dto.VeneerLayer.Inner,
                    Outer = dto.VeneerLayer.Outer
                },
                ComponentId = dto.ComponentId
            };

            _context.SubComponents.Add(sub);
            await _context.SaveChangesAsync();

            dto.Id = sub.Id;
            return CreatedAtAction(nameof(GetSubcomponent), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubcomponent(int id, SubcomponentDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var sub = await _context.SubComponents.FindAsync(id);
            if (sub == null) return NotFound();

            sub.Name = dto.Name;
            sub.Material = dto.Material;
            sub.CustomNotes = dto.CustomNotes;
            sub.Count = dto.Count;
            sub.TotalQuantity = dto.TotalQuantity;
            sub.DetailSize = new SizeDetail
            {
                Length = dto.DetailSize.Length,
                Width = dto.DetailSize.Width,
                Thickness = dto.DetailSize.Thickness
            };
            sub.CuttingSize = new SizeDetail
            {
                Length = dto.CuttingSize.Length,
                Width = dto.CuttingSize.Width,
                Thickness = dto.CuttingSize.Thickness
            };
            sub.FinalSize = new SizeDetail
            {
                Length = dto.FinalSize.Length,
                Width = dto.FinalSize.Width,
                Thickness = dto.FinalSize.Thickness
            };
            sub.VeneerLayer = new VeneerLayer
            {
                Inner = dto.VeneerLayer.Inner,
                Outer = dto.VeneerLayer.Outer
            };
            sub.ComponentId = dto.ComponentId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubcomponent(int id)
        {
            var sub = await _context.SubComponents.FindAsync(id);
            if (sub == null) return NotFound();

            _context.SubComponents.Remove(sub);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
