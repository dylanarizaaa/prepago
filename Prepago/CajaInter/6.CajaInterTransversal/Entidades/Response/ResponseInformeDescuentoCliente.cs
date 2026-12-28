namespace _6.CajaInterTransversal.Entidades.Response;

public class ResponseInformeDescuentoCliente
{
    public long IdPrepagoCliente { get; set; }

    public string NombreCliente { get; set; } = string.Empty;

    public string NumeroDocumento { get; set; } = string.Empty;

    public decimal DescuentoPagoEnCasa { get; set; }

    public decimal DescuentoFlete { get; set; }

    public string TipoDescuento { get; set; } = string.Empty;

    public string RangoDescuento { get; set; } = string.Empty;

    public DateTime FechaInicialDescuento { get; set; }

    public DateTime FechaFinalDescuento { get; set; }

    public int NumeroMovilizados { get; set; }

    public int MovilizadosInterPay { get; set; }
    public string Estado { get; set; } = string.Empty;
}
