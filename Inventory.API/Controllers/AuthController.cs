using Inventory.API.DTOs.Auth;
using Inventory.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("signup")]
    public async Task<IActionResult> Signup(SignupRequest request)
    {
        var result = await authService.SignupAsync(request);
        return result switch
        {
            SignupResult.Success => StatusCode(StatusCodes.Status201Created, new { message = "Company and admin created successfully." }),
            SignupResult.CompanyExists => Conflict(new { error = "Company name is already in use." }),
            _ => Conflict(new { error = "Username is already in use." })
        };
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var token = await authService.LoginAsync(request);
        return token is null ? Unauthorized(new { error = "Invalid username or password." }) : Ok(new LoginResponse(token));
    }
}