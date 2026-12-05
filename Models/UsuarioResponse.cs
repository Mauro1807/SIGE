namespace SIGE.Models;

public class UsuarioResponse
{
    public int id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string? telefono { get; set; }
    public string rol { get; set; } = string.Empty;
    public bool? activo { get; set; }
    public DateTime? fecha_creacion { get; set; }
}
