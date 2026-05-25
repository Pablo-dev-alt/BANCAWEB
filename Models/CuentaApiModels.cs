namespace BancaWeb.Models;

public class CrearCuentaRequest
{
    public string PrimerNombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public Moneda Moneda { get; set; }
    public Departamento Departamento { get; set; }
    public decimal SaldoInicial { get; set; }
}

public class CuentaDto
{
    public int Id { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public string NombreTitular { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
}

public class CuentaSimpleDto
{
    public int Id { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
}
