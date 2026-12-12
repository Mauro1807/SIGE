using Microsoft.EntityFrameworkCore;
using SIGE.Api.Interfaces;
using SIGE.Data;
using SIGE.Models;

namespace SIGE.Api.Repository;

public class PagoRepository : IPagoRepository
{
    private readonly SigeDbContext _context;

    public PagoRepository(SigeDbContext context)
    {
        _context = context;
    }

    public async Task<List<pago>> GetAllAsync()
    {
        return await _context.pagos
            .AsNoTracking()
            .Include(p => p.usuario)
            .Include(p => p.administrador)
            .Include(p => p.cuota_alquiler)
            .Include(p => p.gasto_comun)
            .OrderByDescending(p => p.fecha_registro)
            .ToListAsync();
    }

    public async Task<pago?> GetByIdAsync(int id)
    {
        return await _context.pagos
            .Include(p => p.usuario)
            .Include(p => p.administrador)
            .Include(p => p.cuota_alquiler)
            .Include(p => p.gasto_comun)
            .FirstOrDefaultAsync(p => p.id == id);
    }

    public async Task AddAsync(pago pago)
    {
        pago.estado = "REPORTADO";
        pago.fecha_registro = DateTime.Now;

        _context.pagos.Add(pago);

        await _context.SaveChangesAsync();
    }

    public async Task<cuotas_alquiler?> GetCuotaAsync(int cuotaId)
    {
        return await _context.cuotas_alquilers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.id == cuotaId);
    }

    public async Task<obligaciones_gastos_comune?> GetGastoComunAsync(int gastoComunId)
    {
        return await _context.obligaciones_gastos_comunes
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.id == gastoComunId);
    }

    public async Task<decimal> GetTotalPagadoCuotaAsync(int cuotaId)
    {
        return await _context.pagos
            .Where(p => p.cuota_alquiler_id == cuotaId &&
                        p.estado == "APROBADO")
            .SumAsync(p => (decimal?)p.monto) ?? 0;
    }

    public async Task<decimal> GetTotalPagadoGastoComunAsync(int gastoComunId)
    {
        return await _context.pagos
            .Where(p => p.gasto_comun_id == gastoComunId &&
                        p.estado == "APROBADO")
            .SumAsync(p => (decimal?)p.monto) ?? 0;
    }

    public async Task<bool> UsuarioTieneCuotaAsync(int usuarioId, int cuotaId)
    {
        return await _context.contrato_usuarios
            .AnyAsync(cu =>
                cu.usuario_id == usuarioId &&
                cu.activo &&
                cu.contrato.cuotas_alquilers.Any(c => c.id == cuotaId));
    }

    public async Task<bool> UsuarioTieneGastoComunAsync(int usuarioId, int gastoComunId)
    {
        return await _context.contrato_usuarios
            .AnyAsync(cu =>
                cu.usuario_id == usuarioId &&
                cu.activo &&
                cu.contrato.unidad_id ==
                    _context.obligaciones_gastos_comunes
                        .Where(g => g.id == gastoComunId)
                        .Select(g => g.unidad_id)
                        .FirstOrDefault());
    }


    public async Task<bool> AprobarAsync(
        int pagoId,
        int administradorId)
    {
        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var pago = await _context.pagos
                .FirstOrDefaultAsync(p => p.id == pagoId);

            if (pago == null || pago.estado != "REPORTADO")
                return false;

            // El pago debe corresponder a una sola obligación.
            if (pago.cuota_alquiler_id.HasValue ==
                pago.gasto_comun_id.HasValue)
                return false;

            pago.estado = "APROBADO";
            pago.administrador_id = administradorId;
            pago.fecha_revision = DateTime.Now;

            await _context.SaveChangesAsync();

            if (pago.cuota_alquiler_id.HasValue)
            {
                var cuota = await _context.cuotas_alquilers
                    .FirstOrDefaultAsync(c =>
                        c.id == pago.cuota_alquiler_id.Value);

                if (cuota == null)
                    return false;

                var totalPagado = await _context.pagos
                    .Where(p =>
                        p.cuota_alquiler_id == cuota.id &&
                        p.estado == "APROBADO")
                    .SumAsync(p => (decimal?)p.monto) ?? 0m;

                cuota.estado = totalPagado >= cuota.monto
                    ? "PAGADA"
                    : "PARCIAL";
            }
            else
            {
                var obligacion = await _context.obligaciones_gastos_comunes
                    .FirstOrDefaultAsync(g =>
                        g.id == pago.gasto_comun_id.Value);

                if (obligacion == null)
                    return false;

                var totalPagado = await _context.pagos
                    .Where(p =>
                        p.gasto_comun_id == obligacion.id &&
                        p.estado == "APROBADO")
                    .SumAsync(p => (decimal?)p.monto) ?? 0m;

                obligacion.estado = totalPagado >= obligacion.monto
                    ? "PAGADA"
                    : "PARCIAL";
            }

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            return true;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }


    public async Task<bool> RechazarAsync(
        int pagoId,
        int administradorId,
        string motivo)
    {
        var pago = await _context.pagos
            .FirstOrDefaultAsync(p => p.id == pagoId);

        if (pago == null || pago.estado != "REPORTADO")
            return false;

        pago.estado = "RECHAZADO";
        pago.administrador_id = administradorId;
        pago.motivo_rechazo = motivo;
        pago.fecha_revision = DateTime.Now;

        await _context.SaveChangesAsync();

        return true;
    }
}