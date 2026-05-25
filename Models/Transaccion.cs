namespace BancaWeb.Models;

public class Transaccion
{
    public int Id { get; set; }
    public string Tipo { get; set; } = ""; // Deposito / Retiro / Transferencia
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Descripcion { get; set; } = "";
    public int CuentaId { get; set; }
    public Cuenta? Cuenta { get; set; }
}

