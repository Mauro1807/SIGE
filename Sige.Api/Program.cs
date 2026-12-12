
using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Api.Repository;
using SIGE.Api.Services;
using SIGE.Data;
using SIGE.Services;


var builder = WebApplication.CreateBuilder(args);

// Controladores de la API
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Documentación OpenAPI
builder.Services.AddOpenApi();

// Conexión a MySQL
builder.Services.AddDbContext<SigeDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")!
    )
);

// Repositorios
builder.Services.AddScoped<
    IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<
    IUnidadeRepository, UnidadeRepository>();

builder.Services.AddScoped<
    IResumenRepository, ResumenRepository>();

builder.Services.AddScoped<
    IContratoRepository, ContratoRepository>();

builder.Services.AddScoped<IPagoRepository, PagoRepository>();

// Servicios
builder.Services.AddScoped<UsuariosService>();

builder.Services.AddScoped<
    IContratoService, ContratoService>();

builder.Services.AddScoped<IPagoService, PagoService>();

builder.Services.AddScoped<
    IGastosComunesRepository, GastosComunesRepository>();

builder.Services.AddScoped<
    IGastosComunesService, GastosComunesService>();

builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();

builder.Services.AddScoped<IProveedorService, ProveedorService>();

var app = builder.Build();

// Configuración de OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
