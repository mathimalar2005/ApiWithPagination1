namespace ApiWithPagination.DTOs;

public record PurchaseDto(
    int Id,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitCost,
    decimal TotalCost,       // Quantity × UnitCost
    DateTime PurchaseDate,
    string Supplier
);

public record CreatePurchaseDto(
    int ProductId,
    int Quantity,
    decimal UnitCost,
    string Supplier
);