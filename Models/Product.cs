namespace ApiWithPagination.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; } = 0;  // ← புதுசா add பண்ணு
    public int CategoryId { get; set; }
    public Category? Category { get; set; }


}