
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class ResumenService : IResumenService
{
    private readonly IResumenRepository _repository;

    public ResumenService(IResumenRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResumenResponse> GetResumenAsync()
    {
        return await _repository.GetResumenAsync();
    }
}

