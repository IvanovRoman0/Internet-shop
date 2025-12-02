using Microsoft.EntityFrameworkCore;

namespace InternetShopAPI.Services;

public interface ICartService
{
    Task<CartResponse> GetCart(int userId);
    Task<CartResponse> AddToCart(int userId, AddToCartDto dto);
    Task RemoveFromCart(int userId, int cartItemId);
    Task<CartResponse> SendToManager(int userId);
    Task<List<CartResponse>> GetSentCarts();
}

public class CartService : ICartService
{
    private readonly AppDbContext _context;

    public CartService(AppDbContext context) => _context = context;


    public async Task<CartResponse> GetCart(int userId)
    {
        var cart = await GetOrCreateCart(userId);
        return MapToResponse(cart);
    }

    public async Task<CartResponse> AddToCart(int userId, AddToCartDto dto)
    {
        var cart = await GetOrCreateCart(userId);
        var product = await _context.Products.FindAsync(dto.ProductId);

        if (product == null) throw new Exception("Товар не найден");

        var item = cart.CartItems.FirstOrDefault(i => i.ProductId == dto.ProductId);

        if (item != null)
            item.Quantity += dto.Quantity;
        else
            cart.CartItems.Add(new CartItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                AddedAt = DateTime.UtcNow
            });

        await _context.SaveChangesAsync();
        return MapToResponse(cart);
    }

    public async Task RemoveFromCart(int userId, int cartItemId)
    {
        var cart = await GetOrCreateCart(userId);
        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);

        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<CartResponse> SendToManager(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Status == CartStatus.Active);

        if (cart == null || !cart.CartItems.Any())
            throw new Exception("Корзина пуста");

        cart.Status = CartStatus.SentToManager;
        cart.SentToManagerAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToResponse(cart);
    }

    public async Task<List<CartResponse>> GetSentCarts()
    {
        var carts = await _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(i => i.Product)
            .Include(c => c.User)
            .Where(c => c.Status == CartStatus.SentToManager)
            .OrderByDescending(c => c.SentToManagerAt)
            .ToListAsync();

        return carts.Select(MapToResponse).ToList();
    }

    private async Task<Cart> GetOrCreateCart(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId && c.Status == CartStatus.Active);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId,
                Status = CartStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    private CartResponse MapToResponse(Cart cart)
    {
        return new CartResponse
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Status = cart.Status.ToString(),
            Total = cart.Total,
            SentToManagerAt = cart.SentToManagerAt,
            Items = cart.CartItems.Select(i => new CartItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? "",
                Price = i.Product?.Price ?? 0,
                Quantity = i.Quantity
            }).ToList()
        };
    }
}