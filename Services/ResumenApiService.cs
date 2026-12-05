
using SIGE.Models;
using System.Net.Http.Json;

namespace SIGE.Services;

public class ResumenApiService
{
    private readonly HttpClient _http;

    public ResumenApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("SIGEApi");
    }

    public async Task<ResumenResponse?> GetResumenAsync()
    {
        return await _http.GetFromJsonAsync<ResumenResponse>(
            "api/resumen"
        );
    }
}

