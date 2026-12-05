using SIGE.Models;
using System.Net.Http.Json;

namespace SIGE.Services;

public class UsuarioApiService
{
    private readonly HttpClient _http;

    public UsuarioApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("SIGEApi");
    }

    public async Task<List<UsuarioResponse>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<UsuarioResponse>>(
            "api/usuarios"
        ) ?? new List<UsuarioResponse>();
    }

    public async Task<bool> CrearAsync(usuario nuevo)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/usuarios", nuevo);

        return respuesta.IsSuccessStatusCode;
    }

    public async Task<bool> CambiarEstadoAsync(int id)
    {
        var respuesta = await _http.PatchAsync(
            $"api/usuarios/{id}/estado", null);

        return respuesta.IsSuccessStatusCode;
    }
}