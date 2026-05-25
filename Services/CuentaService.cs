using BancaWeb.Data;
using BancaWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BancaWeb.Services;

public class CuentaService
{
    private readonly AppDbContext _db;
    public CuentaService(AppDbContext db) => _db = db;

    // Genera numero de cuenta: {CM}-{CD}-{CORRELATIVO}
    private async Task<string> GenerarNumeroCuenta(Moneda moneda, Departamento departamento)
    {
        string cm = moneda == Moneda.BOLIVIANOS ? "201" : "202";
        string cd = ((int)departamento).ToString("D2");
        int total = await _db.Cuentas.CountAsync() + 1;
        string correlativo = total.ToString("D6");
        return $"{cm}-{cd}-{correlativo}";
    }

    public async Task<Cuenta> CrearCuenta(string primerNombre, string apellidoPaterno,
        Moneda moneda, Departamento departamento, decimal saldoInicial = 0)
    {
        if (saldoInicial < 0)
            throw new Exception("El saldo inicial no puede ser negativo.");

        var cuenta = new Cuenta
        {
            PrimerNombre    = primerNombre.ToUpper(),
            ApellidoPaterno = apellidoPaterno.ToUpper(),
            NombreTitular   = $"{primerNombre.ToUpper()} {apellidoPaterno.ToUpper()}",
            Moneda          = moneda,
            Departamento    = departamento,
            Saldo           = saldoInicial,
            Activo          = true
        };

        cuenta.NumeroCuenta = await GenerarNumeroCuenta(moneda, departamento);
        _db.Cuentas.Add(cuenta);

        // Si tiene saldo inicial, registrar como movimiento de ABONO
        if (saldoInicial > 0)
        {
            _db.Movimientos.Add(new Movimiento
            {
                Cuenta           = cuenta,
                MonedaMovimiento = moneda,
                TipoTransaccion   = TipoTransaccion.ABONO,
                Monto            = saldoInicial,
                MontoAplicado    = saldoInicial,
                Descripcion      = "Saldo inicial"
            });
        }

        await _db.SaveChangesAsync();
        return cuenta;
    }

    public async Task<bool> EliminarCuenta(int id)
    {
        var cuenta = await _db.Cuentas.FindAsync(id);
        if (cuenta == null) return false;
        cuenta.Activo = false; // Borrado lógico
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<Cuenta>> ListarCuentas() =>
        await _db.Cuentas.Where(c => c.Activo).ToListAsync();

    public async Task<List<CuentaDto>> ObtenerCuentasDto() =>
        await _db.Cuentas
            .Where(c => c.Activo)
            .Select(c => new CuentaDto
            {
                Id = c.Id,
                NumeroCuenta = c.NumeroCuenta,
                Departamento = c.Departamento.ToString().Replace("_", " "),
                NombreTitular = c.NombreTitular,
                Moneda = c.Moneda.ToString(),
                Saldo = c.Saldo
            })
            .ToListAsync();

    public async Task<List<CuentaSimpleDto>> ObtenerCuentasSimple() =>
        await _db.Cuentas
            .Where(c => c.Activo)
            .Select(c => new CuentaSimpleDto
            {
                Id = c.Id,
                NumeroCuenta = c.NumeroCuenta
            })
            .ToListAsync();
}