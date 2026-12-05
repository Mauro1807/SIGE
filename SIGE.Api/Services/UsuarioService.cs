
using SIGE.Api.Interfaces;
using SIGE.Models;

namespace SIGE.Api.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repository;

    public UsuarioService(IUsuarioRepository repository)
    {
        _repository = repository;
    }

    private UsuarioResponse MapearUsuario(usuario usuario)
    {
        return new UsuarioResponse
        {
            id = usuario.id,
            nombre = usuario.nombre,
            apellido = usuario.apellido,
            email = usuario.email,
            telefono = usuario.telefono,
            rol = usuario.rol,
            activo = usuario.activo,
            fecha_creacion = usuario.fecha_creacion
        };
    }

    public async Task<List<UsuarioResponse>> GetAllAsync()
    {
        var usuarios = await _repository.GetAllAsync();

        return usuarios.Select(MapearUsuario).ToList();
    }

    public async Task<UsuarioResponse?> GetByIdAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);

        if (usuario == null)
            return null;

        return MapearUsuario(usuario);
    }

    public async Task<UsuarioResponse?> CreateAsync(usuario usuario)
    {
        bool existeEmail = await _repository.EmailExistsAsync(usuario.email);

        if (existeEmail)
            return null;

        await _repository.AddAsync(usuario);

        return MapearUsuario(usuario);
    }

    public async Task<UsuarioResponse?> UpdateAsync(int id, usuario usuario)
    {
        var existente = await _repository.GetByIdAsync(id);

        if (existente == null)
            return null;

        bool existeEmail = await _repository.EmailExistsAsync(
            usuario.email, id);

        if (existeEmail)
            return null;

        existente.nombre = usuario.nombre;
        existente.apellido = usuario.apellido;
        existente.email = usuario.email;
        existente.telefono = usuario.telefono;
        existente.rol = usuario.rol;

        await _repository.UpdateAsync(existente);

        return MapearUsuario(existente);
    }

    public async Task<bool> CambiarEstadoAsync(int id)
    {
        var usuario = await _repository.GetByIdAsync(id);

        if (usuario == null)
            return false;

        if (usuario.activo == true)
        {
            bool tieneContratoActivo =
                await _repository.TieneContratoActivoAsync(id);

            if (tieneContratoActivo)
                return false;
        }

        usuario.activo = !(usuario.activo ?? false);

        await _repository.UpdateAsync(usuario);

        return true;
    }
}
