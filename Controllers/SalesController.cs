using ApiWithPagination.Data;
using ApiWithPagination.DTOs;
using ApiWithPagination.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiWithPagination.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _db;
    public SalesController(AppDbContext db) => _db = db;

    // GET /api/sales
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _db.Sales
            .Include(s => s.Product)
            .Select(s => new SaleDto(
                s.Id,
                s.ProductId,
                s.Product!.Name,
                s.Quantity,
                s.UnitPrice,
                s.Quantity * s.UnitPrice,
                s.SaleDate,
                s.Customer,
                s.Product.Stock
            ))
            .ToListAsync();

        return Ok(sales);
    }

    // GET /api/sales/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var s = await _db.Sales
            .Include(s => s.Product)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (s is null) return NotFound();

        return Ok(new SaleDto(
            s.Id, s.ProductId, s.Product!.Name,
            s.Quantity, s.UnitPrice,
            s.Quantity * s.UnitPrice,
            s.SaleDate, s.Customer,
            s.Product.Stock
        ));
    }

    // POST /api/sales
    [HttpPost]
    public async Task<IActionResult> Create(CreateSaleDto dto)
    {
        // ── Validation ────────────────────────────────────────
        var product = await _db.Products.FindAsync(dto.ProductId);

        if (product is null)
            return NotFound($"Product {dto.ProductId} not found");

        if (dto.Quantity <= 0)
            return BadRequest("Quantity must be greater than 0");

        // Stock sufficient-ஆ check பண்ணு ← Key validation
        if (product.Stock < dto.Quantity)
            return BadRequest(new
            {
                Message = "Insufficient stock",
                RequestedQty = dto.Quantity,
                AvailableStock = product.Stock,
                ShortfallQty = dto.Quantity - product.Stock
            });

        // ── Transaction ───────────────────────────────────────
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            // 1. Sale record save பண்ணு
            var sale = new Sale
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                Customer = dto.Customer,
                SaleDate = DateTime.UtcNow
            };

            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();        // sale save

            // 2. Stock குறை பண்ணு
            product.Stock -= dto.Quantity;
            await _db.SaveChangesAsync();        // stock update

            // 3. Commit
            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetById), new { id = sale.Id },
                new SaleDto(
                    sale.Id, sale.ProductId, product.Name,
                    sale.Quantity, sale.UnitPrice,
                    sale.Quantity * sale.UnitPrice,
                    sale.SaleDate, sale.Customer,
                    product.Stock                // updated stock
                ));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, $"Transaction failed: {ex.Message}");
        }
        // ── Transaction end ───────────────────────────────────
    }
}