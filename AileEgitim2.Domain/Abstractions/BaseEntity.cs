namespace AileEgitim2.Domain.Abstractions;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTimeOffset CreateAt { get; set; }
    public DateTimeOffset? UpdateAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    
    public bool IsDeleted { get; set; }
}