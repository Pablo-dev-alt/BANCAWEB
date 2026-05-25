namespace BancaWeb.Models;

public class Movimiento
{
    public int Id { get; set; }
    public int CuentaId { get; set; }
    public Cuenta? Cuenta { get; set; }
    public Moneda MonedaMovimiento { get; set; }
    public TipoTransaccion TipoTransaccion { get; set; }
    public decimal Monto { get; set; }          // Monto original ingresado
    public decimal MontoAplicado { get; set; }  // Monto ya convertido aplicado a la cuenta
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Descripcion { get; set; } = "";
}