using AileEgitim2.Domain.Abstractions;

namespace AileEgitim2.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}