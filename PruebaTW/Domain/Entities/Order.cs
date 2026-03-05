namespace PruebaTW.Domain.Entities;

public partial class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
