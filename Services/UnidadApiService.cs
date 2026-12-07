using SIGE.Models;
using System.Net.Http.Json;

namespace SIGE.Services;

public class UnidadApiService
{
    private readonly HttpClient _http;

    public UnidadApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("SIGEApi");
    }

    public async Task<List<UnidadeResponse>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<UnidadeResponse>>("api/unidades")
            ?? new List<UnidadeResponse>();
    }
}
