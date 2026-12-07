
using Microsoft.EntityFrameworkCore;
using SIGE.Data;
using SIGE.Api.Interfaces;
using SIGE.Api.Repository;
using SIGE.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar los Controllers
builder.Services.AddControllers();

// Registrar Repository y Services
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IResumenRepository, ResumenRepository>();
builder.Services.AddScoped<IResumenService, ResumenService>();
builder.Services.AddScoped<IUnidadeRepository, UnidadeRepository>();
builder.Services.AddScoped<IUnidadeService, UnidadeService>();

// Configurar la conexión con MySQL
var connection = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión DefaultConnection.");

builder.Services.AddDbContext<SigeDbContext>(options =>
    options.UseMySQL(connection));

// Configurar OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// Prueba temporal de conexión con MySQL
app.MapGet("/api/diagnostico/conexion", async (SigeDbContext db) =>
{
    try
    {
        bool conectado = await db.Database.CanConnectAsync();

        return conectado
            ? Results.Ok("Conexión con MySQL correcta.")
            : Results.Problem("No se pudo conectar con MySQL.");
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();
