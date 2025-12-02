using InternetShopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InternetShopAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ManagerController : BaseController // ← Наследовать от BaseController
{
    private readonly ICartService _cart;

    public ManagerController(ICartService cart, IHttpContextAccessor httpContextAccessor)
        : base(httpContextAccessor)
    {
        _cart = cart;
    }

    [HttpGet("carts")]
    public async Task<IActionResult> GetSentCarts()
    {
        CheckRole("Manager"); // ← Проверяем роль
        try
        {
            var carts = await _cart.GetSentCarts();
            return Ok(carts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}