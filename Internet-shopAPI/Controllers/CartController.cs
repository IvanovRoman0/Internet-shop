using InternetShopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InternetShopAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : BaseController 
{
    private readonly ICartService _cart;

    public CartController(ICartService cart, IHttpContextAccessor httpContextAccessor)
        : base(httpContextAccessor) 
    {
        _cart = cart;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId(); 
        var cart = await _cart.GetCart(userId);
        return Ok(cart);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(AddToCartDto dto)
    {
        var userId = GetUserId();
        var cart = await _cart.AddToCart(userId, dto);
        return Ok(cart);
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendToManager()
    {
        var userId = GetUserId();
        var cart = await _cart.SendToManager(userId);
        return Ok(cart);
    }

    [HttpDelete("item/{cartItemId}")]
    public async Task<IActionResult> RemoveFromCart(int cartItemId)
    {
        var userId = GetUserId();
        await _cart.RemoveFromCart(userId, cartItemId);
        return Ok(new { message = "Товар удален из корзины" });
    }
}