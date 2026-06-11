namespace ApiWithPagination.Models;

public class Sale
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public string Customer { get; set; } = string.Empty;

    // Navigation property
    public Product? Product { get; set; }
}