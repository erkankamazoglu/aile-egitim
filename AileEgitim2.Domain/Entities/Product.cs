using AileEgitim2.Domain.Abstractions;

namespace AileEgitim2.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}