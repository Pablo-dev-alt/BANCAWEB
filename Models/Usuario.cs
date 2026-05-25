namespace BancaWeb.Models;

public class Usuario
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();
}

// se crea la clase Usuario con sus propiedades Id, NombreCompleto, Email, PasswordHash y una colección de Cuentas. 
//Esta clase representa a un usuario en el sistema bancario.