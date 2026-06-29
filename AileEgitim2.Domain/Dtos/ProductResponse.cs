using AileEgitim2.Domain.Abstractions;

namespace AileEgitim2.Domain.Dtos;

public class ProductResponse : BaseEntityDto
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = default!;
}