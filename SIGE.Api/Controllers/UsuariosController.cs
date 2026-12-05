
using Microsoft.AspNetCore.Mvc;
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _service.GetAllAsync();

        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var usuario = await _service.GetByIdAsync(id);

        if (usuario == null)
            return NotFound("Usuario inexistente");

        return Ok(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> Post(usuario usuario)
    {
        var creado = await _service.CreateAsync(usuario);

        if (creado == null)
            return Conflict("El email ya existe");

        return CreatedAtAction(
            nameof(GetById),
            new { id = creado.id },
            creado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, usuario usuario)
    {
        var actualizado = await _service.UpdateAsync(id, usuario);

        if (actualizado == null)
            return Conflict("El usuario no existe o el email ya está registrado");

        return Ok(actualizado);
    }

    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var cambiado = await _service.CambiarEstadoAsync(id);

        if (!cambiado)
            return Conflict("No se puede cambiar el estado: el usuario no existe o tiene un contrato activo");

        return Ok("Estado del usuario actualizado correctamente");
    }
}
