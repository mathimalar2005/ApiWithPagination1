using ApiWithPagination.Data;
using ApiWithPagination.DTOs;
using ApiWithPagination.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiWithPagination.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly AppDbContext _db;

    public PurchasesController(AppDbContext db) => _db = db;

    // GET /api/purchases
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var purchases = await _db.Purchases
            .Include(p => p.Product)
            .Select(p => new PurchaseDto(
                p.Id,
                p.ProductId,
                p.Product!.Name,
                p.Quantity,
                p.UnitCost,
                p.Quantity * p.UnitCost,   // TotalCost
                p.PurchaseDate,
                p.Supplier
            ))
            .ToListAsync();

        return Ok(purchases);
    }

    // GET /api/purchases/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Purchases
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (p is null) return NotFound();

        return Ok(new PurchaseDto(
            p.Id, p.ProductId, p.Product!.Name,
            p.Quantity, p.UnitCost,
            p.Quantity * p.UnitCost,
            p.PurchaseDate, p.Supplier
        ));
    }

    // POST /api/purchases  ← Transaction here
    [HttpPost]
    public async Task<IActionResult> Create(CreatePurchaseDto dto)
    {
        // Product exist பண்றதா check பண்ணு
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null)
            return NotFound($"Product {dto.ProductId} not found");

        if (dto.Quantity <= 0)
            return BadRequest("Quantity must be greater than 0");

        // ── EF Core Transaction ──────────────────────────────
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Purchase record save பண்ணு
            var purchase = new Purchase
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitCost = dto.UnitCost,
                Supplier = dto.Supplier,
                PurchaseDate = DateTime.UtcNow
            };

            _db.Purchases.Add(purchase);
            await _db.SaveChangesAsync();   // purchase save

            // 2. Product stock update பண்ணு
            product.Stock += dto.Quantity;
            await _db.SaveChangesAsync();   // stock update

            // 3. Both success — commit பண்ணு
            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetById), new { id = purchase.Id },
                new PurchaseDto(
                    purchase.Id, purchase.ProductId, product.Name,
                    purchase.Quantity, purchase.UnitCost,
                    purchase.Quantity * purchase.UnitCost,
                    purchase.PurchaseDate, purchase.Supplier
                ));
        }
        catch (Exception ex)
        {
            // Error வந்தா rollback — stock மாறாது, purchase save ஆகாது
            await transaction.RollbackAsync();
            return StatusCode(500, $"Transaction failed: {ex.Message}");
        }
        // ── Transaction end ──────────────────────────────────
    }
}