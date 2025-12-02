using InternetShopAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InternetShopAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        try
        {
            var result = await _auth.Register(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            var result = await _auth.Login(dto);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _auth.Logout();
        return Ok(new { message = "Вы вышли из системы" });
    }

    [HttpGet("current")]
    public IActionResult GetCurrentUser()
    {
        var userId = _auth.GetCurrentUserId();
        var userRole = _auth.GetCurrentUserRole();

        if (userId == null)
            return Unauthorized(new { error = "Не авторизован" });

        return Ok(new
        {
            userId,
            userRole,
            isAuthenticated = true
        });
    }
}