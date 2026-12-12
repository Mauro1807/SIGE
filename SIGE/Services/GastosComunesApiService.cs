
using System.Net.Http.Json;

namespace SIGE.Services;

public class GastosComunesApiService
{
    private readonly HttpClient _http;

    public GastosComunesApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ConfiguracionGastoDto>> ObtenerConfiguracionesAsync()
    {
        return await _http.GetFromJsonAsync<List<ConfiguracionGastoDto>>(
            "api/GastosComunes/configuraciones")
            ?? throw new InvalidOperationException(
                "La API no devolvió las configuraciones de gastos comunes.");
    }

    public async Task<List<ObligacionGastoDto>> ObtenerObligacionesAsync()
    {
        return await _http.GetFromJsonAsync<List<ObligacionGastoDto>>(
            "api/GastosComunes/obligaciones")
            ?? throw new InvalidOperationException(
                "La API no devolvió las obligaciones de gastos comunes.");
    }

    public async Task<List<AdministradorGastoDto>> ObtenerAdministradoresActivosAsync()
    {
        var usuarios = await _http.GetFromJsonAsync<List<UsuarioGastoDto>>(
            "api/usuarios")
            ?? throw new InvalidOperationException(
                "La API no devolvió los usuarios.");

        return usuarios
            .Where(u => u.Rol == "ADMIN" && u.Activo == true)
            .Select(u => new AdministradorGastoDto(
                u.Id,
                u.Nombre,
                u.Apellido
            ))
            .ToList();
    }

    public async Task CrearConfiguracionAsync(
        CrearConfiguracionGastoDto configuracion)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/GastosComunes/configuraciones",
            configuracion);

        if (!respuesta.IsSuccessStatusCode)
        {
            var error = await respuesta.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Error al crear la configuración: {error}");
        }
    }
}

public record UsuarioGastoDto(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono,
    string? Rol,
    bool? Activo
);

public record AdministradorGastoDto(
    int Id,
    string Nombre,
    string Apellido
);

public record ConfiguracionGastoDto(
    int id,
    DateTime periodo,
    decimal monto_mensual,
    DateTime fecha_vencimiento,
    int administrador_id
);

public record ObligacionGastoDto(
    int id,
    int unidad_id,
    DateTime periodo,
    decimal monto,
    DateTime fecha_vencimiento,
    string? estado,
    int configuracion_id
);

public record CrearConfiguracionGastoDto(
    DateTime periodo,
    decimal monto_mensual,
    DateTime fecha_vencimiento,
    int administrador_id
);
