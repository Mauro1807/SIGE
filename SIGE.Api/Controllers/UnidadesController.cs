using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/unidades")]
public class UnidadesController : ControllerBase
{
    private readonly IUnidadeService _service;

    public UnidadesController(IUnidadeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var unidades = await _service.GetAllAsync();

        return Ok(unidades);
    }
}
