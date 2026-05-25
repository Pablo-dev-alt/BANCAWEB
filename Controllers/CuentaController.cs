using Microsoft.AspNetCore.Mvc;
using BancaWeb.Models;
using BancaWeb.Services;

namespace BancaWeb.Controllers;

public class CuentaController : Controller
{
    private readonly CuentaService _cuentaService;
    public CuentaController(CuentaService cuentaService) => _cuentaService = cuentaService;

    public async Task<IActionResult> Index()
    {
        var cuentas = await _cuentaService.ListarCuentas();
        return View(cuentas);
    }

    public IActionResult Crear() => View();

    [HttpPost]
    public async Task<IActionResult> Crear(string primerNombre, string apellidoPaterno,
        Moneda moneda, Departamento departamento, decimal saldoInicial)
    {
        try
        {
            await _cuentaService.CrearCuenta(primerNombre, apellidoPaterno, moneda, departamento, saldoInicial);
            TempData["Exito"] = "Cuenta creada exitosamente.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _cuentaService.EliminarCuenta(id);
        TempData["Exito"] = "Cuenta eliminada correctamente.";
        return RedirectToAction("Index");
    }
}