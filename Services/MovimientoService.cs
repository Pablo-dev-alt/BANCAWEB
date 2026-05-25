using BancaWeb.Data;
using BancaWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BancaWeb.Services;

public class MovimientoService
{
    private readonly AppDbContext _db;
    public MovimientoService(AppDbContext db) => _db = db;

    // Tabla de conversion segun el README
    private decimal CalcularMontoAplicado(Moneda monedaCuenta, TipoTransaccion tipo, Moneda monedaMovimiento, decimal monto)
    {
        return (monedaCuenta, tipo, monedaMovimiento) switch
        {
            (Moneda.BOLIVIANOS, TipoTransaccion.DEBITO, Moneda.BOLIVIANOS) => Math.Round(monto, 2),
            (Moneda.BOLIVIANOS, TipoTransaccion.DEBITO, Moneda.DOLARES) => Math.Round(monto * TipoCambio.DOL_A_BOL, 2),
            (Moneda.DOLARES, TipoTransaccion.DEBITO, Moneda.BOLIVIANOS) => Math.Round(monto / TipoCambio.BOL_A_DOL, 2),
            (Moneda.DOLARES, TipoTransaccion.DEBITO, Moneda.DOLARES) => Math.Round(monto, 2),

            (Moneda.BOLIVIANOS, TipoTransaccion.ABONO, Moneda.BOLIVIANOS) => Math.Round(monto, 2),
            (Moneda.BOLIVIANOS, TipoTransaccion.ABONO, Moneda.DOLARES) => Math.Round(monto * TipoCambio.BOL_A_DOL, 2),
            (Moneda.DOLARES, TipoTransaccion.ABONO, Moneda.BOLIVIANOS) => Math.Round(monto / TipoCambio.DOL_A_BOL, 2),
            (Moneda.DOLARES, TipoTransaccion.ABONO, Moneda.DOLARES) => Math.Round(monto, 2),
            _ => throw new Exception("Combinación de moneda/tipo no válida")
        };
    }

    public async Task<Movimiento> CrearMovimiento(int cuentaId, Moneda monedaMovimiento,
        TipoTransaccion tipo, decimal monto, string descripcion = "")
    {
        if (monto == 0) throw new Exception("El monto no puede ser 0.");
        if (tipo == TipoTransaccion.ABONO && monto < 0) throw new Exception("ABONO debe ser positivo.");
        if (tipo == TipoTransaccion.DEBITO && monto > 0) throw new Exception("DEBITO debe ser negativo.");

        var cuenta = await _db.Cuentas.FindAsync(cuentaId)
            ?? throw new Exception("Cuenta no encontrada.");

        decimal montoAplicado = CalcularMontoAplicado(cuenta.Moneda, tipo, monedaMovimiento, monto);

        if (tipo == TipoTransaccion.DEBITO && cuenta.Saldo + montoAplicado < 0)
            throw new Exception("Saldo insuficiente.");

        cuenta.Saldo += montoAplicado;

        var movimiento = new Movimiento
        {
            CuentaId = cuentaId,
            MonedaMovimiento = monedaMovimiento,
            TipoTransaccion = tipo,
            Monto = monto,
            MontoAplicado = montoAplicado,
            Descripcion = descripcion
        };

        _db.Movimientos.Add(movimiento);
        await _db.SaveChangesAsync();
        return movimiento;
    }

    public async Task TransferirEntreCuentas(int cuentaOrigenId, int cuentaDestinoId,
        Moneda monedaMovimiento, decimal monto)
    {
        if (monto <= 0) throw new Exception("El monto de transferencia debe ser positivo.");

        // DEBITO en cuenta origen (monto negativo)
        await CrearMovimiento(cuentaOrigenId, monedaMovimiento,
            TipoTransaccion.DEBITO, -monto, $"Transferencia a cuenta ID {cuentaDestinoId}");

        // ABONO en cuenta destino (monto positivo)
        await CrearMovimiento(cuentaDestinoId, monedaMovimiento,
            TipoTransaccion.ABONO, monto, $"Transferencia desde cuenta ID {cuentaOrigenId}");
    }

    public async Task<List<Movimiento>> ObtenerMovimientosPorCuenta(int cuentaId)
    {
        return await _db.Movimientos
            .Include(m => m.Cuenta)
            .Where(m => m.CuentaId == cuentaId)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }
}