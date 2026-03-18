using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;
    public CartController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetCart() =>
        Ok(await _db.CartItems.Include(ci => ci.Product).ToListAsync());

    [HttpPost("add")]
    public async Task<IActionResult> Add([FromBody] CartItem item)
    {
        if (item.Quantity <= 0) return BadRequest("Quantity must be > 0");
        var product = await _db.Products.FindAsync(item.ProductId);
        if (product == null) return NotFound("Product not found");

        var existing = await _db.CartItems.FirstOrDefaultAsync(ci => ci.ProductId == item.ProductId);
        if (existing != null) existing.Quantity += item.Quantity;
        else _db.CartItems.Add(new CartItem { ProductId = item.ProductId, Quantity = item.Quantity });

        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id)
    {
        var item = await _db.CartItems.FindAsync(id);
        if (item == null) return NotFound();
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}