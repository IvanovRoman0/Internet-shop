using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace InternetShopAPI.Controllers;

[ApiController]
public class BaseController : ControllerBase
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BaseController(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected int GetUserId()
    {
        var userId = _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
        if (userId == null || userId == 0)
            throw new UnauthorizedAccessException("Пользователь не авторизован");
        return userId.Value;
    }

    protected bool IsAuthenticated()
    {
        return _httpContextAccessor.HttpContext?.Session.GetInt32("UserId") != null;
    }

    protected string? GetUserRole()
    {
        return _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
    }

    protected void CheckRole(string requiredRole)
    {
        var userRole = GetUserRole();
        if (userRole != requiredRole)
            throw new UnauthorizedAccessException($"Требуется роль: {requiredRole}");
    }
}