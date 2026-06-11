using ApiWithPagination.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiWithPagination.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly AppDbContext _db;
    public InventoryController(AppDbContext db) => _db = db;

    // GET /api/inventory
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var inventory = await _db.Products
            .Include(p => p.Category)
            .Select(p => new
            {
                p.Id,
                p.Name,
                CategoryName = p.Category!.Name,
                p.Stock,
                p.Price,
                StockValue = p.Stock * p.Price    // total stock value
            })
            .ToListAsync();

        return Ok(inventory);
    }

    // GET /api/inventory/{productId}
    [HttpGet("{productId}")]
    public async Task<IActionResult> GetByProduct(int productId)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product is null) return NotFound();

        // Total purchased
        var totalPurchased = await _db.Purchases
            .Where(p => p.ProductId == productId)
            .SumAsync(p => p.Quantity);

        // Total sold
        var totalSold = await _db.Sales
            .Where(s => s.ProductId == productId)
            .SumAsync(s => s.Quantity);

        return Ok(new
        {
            product.Id,
            product.Name,
            CategoryName = product.Category!.Name,
            product.Price,
            CurrentStock = product.Stock,
            TotalPurchased = totalPurchased,
            TotalSold = totalSold,
            StockValue = product.Stock * product.Price
        });
    }

    // GET /api/inventory/low-stock?threshold=10
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock(
        [FromQuery] int threshold = 10)    // default 10 units
    {
        var lowStock = await _db.Products
            .Include(p => p.Category)
            .Where(p => p.Stock <= threshold)
            .Select(p => new
            {
                p.Id,
                p.Name,
                CategoryName = p.Category!.Name,
                p.Stock,
                Threshold = threshold,
                ShortfallQty = threshold - p.Stock   // எத்தனை தேவை
            })
            .OrderBy(p => p.Stock)   // lowest stock first
            .ToListAsync();

        return Ok(new
        {
            Threshold = threshold,
            Count = lowStock.Count,
            Products = lowStock
        });
    }
}