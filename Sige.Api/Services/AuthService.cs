using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SIGE.Api.Interfaces;
using SIGE.Api.Models;
using SIGE.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SIGE.Api.Services;

public class AuthService
{
    private readonly IUsuarioRepository _repository;
    private readonly PasswordHasher<usuario> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUsuarioRepository repository,
        IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
        _passwordHasher = new PasswordHasher<usuario>();
    }

    public async Task<LoginResponse?> IniciarSesionAsync(
        string email, string password)
    {
        var usuario = await _repository.GetByEmailAsync(email);

        if (usuario == null || usuario.activo != true)
            return null;

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.password_hash,
            password
        );

        if (resultado == PasswordVerificationResult.Failed)
            return null;

        var jwtKey = _configuration["Jwt:Key"]!;

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.id.ToString()),
            new Claim(ClaimTypes.Name, usuario.nombre),
            new Claim(ClaimTypes.Email, usuario.email),
            new Claim(ClaimTypes.Role, usuario.rol)
        };

        var expiration = DateTime.UtcNow.AddMinutes(
            double.Parse(_configuration["Jwt:ExpirationMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return new LoginResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration,
            UsuarioId = usuario.id,
            Nombre = usuario.nombre,
            Apellido = usuario.apellido,
            Email = usuario.email,
            Rol = usuario.rol
        };
    }
}