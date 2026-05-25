namespace BancaWeb.Models;

public class Cuenta
{
    public int Id { get; set; }
    public string NumeroCuenta { get; set; } = "";
    public string NombreTitular { get; set; } = ""; // PrimerNombre + ApellidoPaterno
    public string PrimerNombre { get; set; } = "";
    public string ApellidoPaterno { get; set; } = "";
    public Moneda Moneda { get; set; }
    public Departamento Departamento { get; set; }
    public decimal Saldo { get; set; } = 0;
    public bool Activo { get; set; } = true; // Borrado lógico

    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
}

// se crea la clase Cuenta con sus propiedades 
//Id, NumeroCuenta, Tipo, Saldo, UsuarioId, Usuario 
//para representar la relación con el usuario