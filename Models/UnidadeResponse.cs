namespace SIGE.Models;

public class UnidadeResponse
{
    public int id { get; set; }

    public string numero { get; set; } = string.Empty;

    public int piso { get; set; }

    public string tipo { get; set; } = string.Empty;

    public string? descripcion { get; set; }

    public bool? activa { get; set; }
}
