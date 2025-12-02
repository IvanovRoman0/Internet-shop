using InternetShopAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace InternetShopAPI.Services;

public interface IAuthService
{
    Task<UserResponse> Register(RegisterDto dto);
    Task<UserResponse> Login(LoginDto dto);
    Task Logout();
    int? GetCurrentUserId();
    string? GetCurrentUserRole();
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<UserResponse> Register(RegisterDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            throw new Exception("Пользователь с таким email уже существует");

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Role = dto.Role ?? "Customer",
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        await SetUserSession(user);

        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }

    public async Task<UserResponse> Login(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Неверный email или пароль");

        await SetUserSession(user);

        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }

    public async Task Logout()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            httpContext.Session.Clear();
            await httpContext.Session.CommitAsync();
        }
    }

    public int? GetCurrentUserId()
    {
        return _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
    }

    public string? GetCurrentUserRole()
    {
        return _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
    }

    private async Task SetUserSession(User user)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            httpContext.Session.SetInt32("UserId", user.Id);
            httpContext.Session.SetString("UserEmail", user.Email);
            httpContext.Session.SetString("UserRole", user.Role ?? "Customer");
            httpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");

            await httpContext.Session.CommitAsync();
        }
    }
}