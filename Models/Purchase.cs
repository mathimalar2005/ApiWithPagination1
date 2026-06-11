namespace ApiWithPagination.Models;

public class Purchase
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public string Supplier { get; set; } = string.Empty;

    // Navigation property
    public Product? Product { get; set; }
}