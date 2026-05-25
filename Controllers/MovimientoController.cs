//este controlador maneja las operaciones relacionadas 
//con los movimientos de las cuentas, como crear un nuevo }
//movimiento (débito o abono) y transferir entre cuentas. 
//Utiliza el MovimientoService para realizar la lógica de 
//negocio y el CuentaService para obtener información de las 
//cuentas. Las acciones del controlador manejan las solicitudes 
//HTTP, validan los datos y redirigen a la vista 
//correspondiente con mensajes de éxito o error según sea 
//necesario.
using Microsoft.AspNetCore.Mvc;
using BancaWeb.Models;
using BancaWeb.Services;

namespace BancaWeb.Controllers;

public class MovimientoController : Controller
{
    private readonly MovimientoService _movimientoService;
    private readonly CuentaService _cuentaService;

    public MovimientoController(MovimientoService movimientoService, CuentaService cuentaService)
    {
        _movimientoService = movimientoService;
        _cuentaService = cuentaService;
    }

    public async Task<IActionResult> Index()
    {
        var cuentas = await _cuentaService.ListarCuentas();
        return View(cuentas);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(int cuentaId, Moneda monedaMovimiento,
        TipoTransaccion tipoTransaccion, decimal monto, string descripcion)
    {
        try
        {
            await _movimientoService.CrearMovimiento(cuentaId, monedaMovimiento, tipoTransaccion, monto, descripcion);
            TempData["Exito"] = "Movimiento registrado correctamente.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Transferir(int cuentaOrigenId, int cuentaDestinoId,
        Moneda monedaMovimiento, decimal monto)
    {
        try
        {
            await _movimientoService.TransferirEntreCuentas(cuentaOrigenId, cuentaDestinoId, monedaMovimiento, monto);
            TempData["Exito"] = "Transferencia realizada correctamente.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Historial(int? cuentaId)
    {
        var cuentas = await _cuentaService.ListarCuentas();
        ViewBag.Cuentas = cuentas;
        ViewBag.CuentaSeleccionada = cuentaId;

        if (cuentaId == null)
            return View(new List<BancaWeb.Models.Movimiento>());

        var movimientos = await _movimientoService.ObtenerMovimientosPorCuenta(cuentaId.Value);
        return View(movimientos);
    }
}