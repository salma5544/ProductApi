using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductApi.DTOs;
using ProductApi.Models;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
    {
        var products = await _context.Products
            .Include(p => p.Components)
                .ThenInclude(c => c.SubComponents)
            .ToListAsync();

        var result = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Components = p.Components.Select(c => new ComponentDto
            {
                Id = c.Id,
                Name = c.Name,
                Quantity = c.Quantity,
                Subcomponents = c.SubComponents.Select(s => new SubcomponentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Material = s.Material,
                    CustomNotes = s.CustomNotes,
                    Count = s.Count,
                    TotalQuantity = s.TotalQuantity,
                    DetailSize = s.DetailSize
                }).ToList()
            }).ToList()
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.Components)
                .ThenInclude(c => c.SubComponents)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Components = product.Components.Select(c => new ComponentDto
            {
                Id = c.Id,
                Name = c.Name,
                Quantity = c.Quantity,
                Subcomponents = c.SubComponents.Select(s => new SubcomponentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Material = s.Material,
                    CustomNotes = s.CustomNotes,
                    Count = s.Count,
                    TotalQuantity = s.TotalQuantity,
                    DetailSize = s.DetailSize
                }).ToList()
            }).ToList()
        };

        return Ok(productDto);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> PostProduct(ProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Components = dto.Components.Select(c => new Component
            {
                Name = c.Name,
                Quantity = c.Quantity,
                SubComponents = c.Subcomponents.Select(s => new SubComponent
                {
                    Name = s.Name,
                    Material = s.Material,
                    CustomNotes = s.CustomNotes,
                    Count = s.Count,
                    TotalQuantity = s.TotalQuantity,
                    DetailSize = s.DetailSize
                }).ToList()
            }).ToList()
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutProduct(int id, ProductDto dto)
    {
        if (id != dto.Id)
            return BadRequest();

        var product = await _context.Products
            .Include(p => p.Components)
                .ThenInclude(c => c.SubComponents)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        // Update product fields
        product.Name = dto.Name;
        product.Price = dto.Price;

        // Remove old components
        _context.Components.RemoveRange(product.Components);

        // Add new components from dto
        product.Components = dto.Components.Select(c => new Component
        {
            Name = c.Name,
            Quantity = c.Quantity,
            SubComponents = c.Subcomponents.Select(s => new SubComponent
            {
                Name = s.Name,
                Material = s.Material,
                CustomNotes = s.CustomNotes,
                Count = s.Count,
                TotalQuantity = s.TotalQuantity,
                DetailSize = s.DetailSize
            }).ToList()
        }).ToList();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.Components)
                .ThenInclude(c => c.SubComponents)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
