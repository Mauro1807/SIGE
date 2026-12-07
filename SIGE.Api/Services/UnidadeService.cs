using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class UnidadeService : IUnidadeService
{
    private readonly IUnidadeRepository _repository;

    public UnidadeService(IUnidadeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<UnidadeResponse>> GetAllAsync()
    {
        var unidades = await _repository.GetAllAsync();

        return unidades.Select(u => new UnidadeResponse
        {
            id = u.id,
            numero = u.numero,
            piso = u.piso,
            tipo = u.tipo,
            descripcion = u.descripcion,
            activa = u.activa
        }).ToList();
    }
}
