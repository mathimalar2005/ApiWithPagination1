namespace ApiWithPagination.DTOs;

public record SaleDto(
    int Id,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount,     // Quantity × UnitPrice
    DateTime SaleDate,
    string Customer,
    int RemainingStock       // sale பண்ணிட்டு எத்தனை stock மிச்சம்
);

public record CreateSaleDto(
    int ProductId,
    int Quantity,
    decimal UnitPrice,
    string Customer
);