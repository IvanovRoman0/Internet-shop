using System.ComponentModel.DataAnnotations.Schema;

public enum CartStatus { Active, SentToManager }

public class Cart
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public CartStatus Status { get; set; } = CartStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentToManagerAt { get; set; }

    public User User { get; set; } = null!;
    public List<CartItem> CartItems { get; set; } = new();

    [NotMapped]
    public decimal Total => CartItems?.Sum(i => i.Quantity * i.Product?.Price ?? 0) ?? 0;
}