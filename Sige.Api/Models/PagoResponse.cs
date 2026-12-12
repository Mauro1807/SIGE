namespace SIGE.Models;

public class PagoResponse
{
    public int id { get; set; }

    public int? cuota_alquiler_id { get; set; }
    public int? gasto_comun_id { get; set; }

    public int usuario_id { get; set; }
    public string nombre_inquilino { get; set; } = string.Empty;
    public string apellido_inquilino { get; set; } = string.Empty;

    public decimal monto { get; set; }
    public DateTime fecha_pago { get; set; }
    public string comprobante_archivo { get; set; } = string.Empty;

    public string? estado { get; set; }

    public int? administrador_id { get; set; }
    public string? motivo_rechazo { get; set; }

    public DateTime? fecha_registro { get; set; }
    public DateTime? fecha_revision { get; set; }
}