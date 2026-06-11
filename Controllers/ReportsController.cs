using ApiWithPagination.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiWithPagination.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    // GET /api/reports/purchases-summary
    [HttpGet("purchases-summary")]
    public async Task<IActionResult> PurchasesSummary()
    {
        var summary = await _db.Purchases
            .Include(p => p.Product)
            .GroupBy(p => new { p.ProductId, p.Product!.Name })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                TotalQtyBought = g.Sum(p => p.Quantity),
                TotalCost = g.Sum(p => p.Quantity * p.UnitCost),
                AvgUnitCost = g.Average(p => p.UnitCost),
                PurchaseCount = g.Count(),
                LastPurchase = g.Max(p => p.PurchaseDate)
            })
            .OrderByDescending(x => x.TotalCost)
            .ToListAsync();

        return Ok(new
        {
            TotalProducts = summary.Count,
            GrandTotalCost = summary.Sum(s => s.TotalCost),
            Summary = summary
        });
    }

    // GET /api/reports/sales-summary
    [HttpGet("sales-summary")]
    public async Task<IActionResult> SalesSummary()
    {
        var summary = await _db.Sales
            .Include(s => s.Product)
            .GroupBy(s => new { s.ProductId, s.Product!.Name })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                TotalQtySold = g.Sum(s => s.Quantity),
                TotalRevenue = g.Sum(s => s.Quantity * s.UnitPrice),
                AvgUnitPrice = g.Average(s => s.UnitPrice),
                SaleCount = g.Count(),
                LastSale = g.Max(s => s.SaleDate)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();

        return Ok(new
        {
            TotalProducts = summary.Count,
            GrandTotalRevenue = summary.Sum(s => s.TotalRevenue),
            Summary = summary
        });
    }

    // GET /api/reports/profit-summary  ← BONUS
    [HttpGet("profit-summary")]
    public async Task<IActionResult> ProfitSummary()
    {
        // Purchase cost per product
        var purchases = await _db.Purchases
            .GroupBy(p => p.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalCost = g.Sum(p => p.Quantity * p.UnitCost)
            })
            .ToListAsync();

        // Sales revenue per product
        var sales = await _db.Sales
            .Include(s => s.Product)
            .GroupBy(s => new { s.ProductId, s.Product!.Name })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                TotalRevenue = g.Sum(s => s.Quantity * s.UnitPrice)
            })
            .ToListAsync();

        // Join பண்ணி profit calculate பண்ணு
        var profit = sales.Select(s =>
        {
            var cost = purchases
                .FirstOrDefault(p => p.ProductId == s.ProductId)?.TotalCost ?? 0;
            return new
            {
                s.ProductId,
                s.ProductName,
                s.TotalRevenue,
                TotalCost = cost,
                Profit = s.TotalRevenue - cost,
                Margin = cost > 0
                    ? Math.Round((s.TotalRevenue - cost) / cost * 100, 2)
                    : 0
            };
        })
        .OrderByDescending(x => x.Profit)
        .ToList();

        return Ok(new
        {
            GrandTotalRevenue = profit.Sum(p => p.TotalRevenue),
            GrandTotalCost = profit.Sum(p => p.TotalCost),
            GrandTotalProfit = profit.Sum(p => p.Profit),
            Products = profit
        });
    }
}