using Microsoft.AspNetCore.Mvc;
using UserRoleManagementApi.Models;      // Pour User, DTOs
using UserRoleManagementApi.Services.Interfaces;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto model)
        => Ok(await _authService.RegisterAsync(model));



    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto model)
    {
        var token = await _authService.LoginAsync(model);
        if (token == null) return Unauthorized();
        return Ok(new { token });
    }
}
