//Se genera el codigo para los enums de la base de datos, se pueden agregar mas enums segun sea necesario
namespace BancaWeb.Models;

public enum Moneda
{
    BOLIVIANOS,
    DOLARES
}

public enum TipoTransaccion
{
    DEBITO,
    CREDITO,
    ABONO
}

public enum Departamento
{
    LA_PAZ = 1,
    ORURO = 2,
    POTOSI = 3,
    PANDO = 4,
    SANTA_CRUZ = 5,
    BENI = 6,
    COCHABAMBA = 7,
    TARIJA = 8,
    CHUQUISACA = 9
}

public static class TipoCambio
{
    public const decimal BOL_A_DOL = 6.86m; //Cotizacion del mercado paralelo, de la compra de bol a USD
    public const decimal DOL_A_BOL = 6.91m; //Cotizacion del mercado paralelo, de la venta de USD a bol
}