using BancaWeb.Models;
using BancaWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancaWeb.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuentaApiController : ControllerBase
{
    private readonly CuentaService _cuentaService;
    public CuentaApiController(CuentaService cuentaService) => _cuentaService = cuentaService;

    [HttpGet]
    public async Task<ActionResult<List<CuentaDto>>> GetCuentas()
    {
        var cuentas = await _cuentaService.ObtenerCuentasDto();
        return Ok(cuentas);
    }

    [HttpGet("simple")]
    public async Task<ActionResult<List<CuentaSimpleDto>>> GetCuentasSimple()
    {
        var cuentas = await _cuentaService.ObtenerCuentasSimple();
        return Ok(cuentas);
    }

    [HttpPost]
    public async Task<ActionResult<CuentaDto>> CrearCuenta([FromBody] CrearCuentaRequest request)
    {
        if (request == null)
            return BadRequest("Solicitud inválida.");

        if (string.IsNullOrWhiteSpace(request.PrimerNombre) || string.IsNullOrWhiteSpace(request.ApellidoPaterno))
            return BadRequest("El nombre y apellido del titular son obligatorios.");

        if (request.SaldoInicial < 0)
            return BadRequest("El saldo inicial no puede ser negativo.");

        try
        {
            var cuenta = await _cuentaService.CrearCuenta(
                request.PrimerNombre,
                request.ApellidoPaterno,
                request.Moneda,
                request.Departamento,
                request.SaldoInicial);

            var dto = new CuentaDto
            {
                Id = cuenta.Id,
                NumeroCuenta = cuenta.NumeroCuenta,
                Departamento = cuenta.Departamento.ToString().Replace("_", " "),
                NombreTitular = cuenta.NombreTitular,
                Moneda = cuenta.Moneda.ToString(),
                Saldo = cuenta.Saldo
            };

            return CreatedAtAction(nameof(GetCuentas), new { id = dto.Id }, dto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarCuenta(int id)
    {
        var eliminado = await _cuentaService.EliminarCuenta(id);
        if (!eliminado)
            return NotFound();

        return NoContent();
    }
}
