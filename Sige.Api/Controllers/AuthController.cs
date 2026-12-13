using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Models;
using SIGE.Api.Services;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("El email y la contraseña son obligatorios.");
        }

        var resultado = await _authService.IniciarSesionAsync(
            request.Email,
            request.Password
        );

        if (resultado == null)
        {
            return Unauthorized("Email o contraseña incorrectos, o usuario inactivo.");
        }

        return Ok(resultado);
    }
}
