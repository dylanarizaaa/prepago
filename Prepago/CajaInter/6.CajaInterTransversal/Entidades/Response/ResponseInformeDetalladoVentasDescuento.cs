using System.Text.Json.Serialization;

namespace _6.CajaInterTransversal.Entidades.Response;

public class ResponseInformeDetalladoVentasDescuento
{
    public string Guia { get; set; } = string.Empty;

    public decimal ValorTransporte { get; set; }

    public decimal ValorSobreflete { get; set; }

    public decimal ValorOtrosServicios { get; set; }

    public decimal ValorComercial { get; set; }

    public decimal ValorTotal { get; set; }

    public decimal DescuentoFlete { get; set; }

    public decimal ValorDescuentoFlete { get; set; }

    public decimal DescuentoPEC { get; set; }

    public decimal ValorDescuentoPEC { get; set; }

    public decimal ValorFinal { get; set; }

    public string Factura { get; set; } = string.Empty;

    public string NombreRemitente { get; set; } = string.Empty;

    public string CedulaRemitente { get; set; } = string.Empty;

    public string DireccionRemitente { get; set; } = string.Empty;

    public string TelefonoRemitente { get; set; } = string.Empty;

    public string NombreDestinatario { get; set; } = string.Empty;

    public string CedulaDestinatario { get; set; } = string.Empty;

    public string DireccionDestinatario { get; set; } = string.Empty;

    public string TelefonoDestinatario { get; set; } = string.Empty;

    public DateTime? Fecha { get; set; }
    public DateTime? FechaEntrega { get; set; }

    public string FormaPago { get; set; } = string.Empty;

    public string TipoServicio { get; set; } = string.Empty;

    public long? IdCentroServicioOrigen { get; set; }

    public string RegionalOrigen { get; set; } = string.Empty;

    public int? IdConvenio { get; set; }

    public string ContraPago { get; set; } = string.Empty;

    [JsonIgnore]
    public int TotalRegistros { get; set; }
}
