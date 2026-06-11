namespace ApiWithPagination.DTOs;

public record ProductDto(
    int Id,
    string Name,
    decimal Price,
    int Stock,           // ← இதை add பண்ணு
    int CategoryId,
    string CategoryName
);