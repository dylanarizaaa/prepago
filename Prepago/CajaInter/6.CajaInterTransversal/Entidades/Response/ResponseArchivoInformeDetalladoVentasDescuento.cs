using System.ComponentModel.DataAnnotations;

namespace _6.CajaInterTransversal.Entidades.Response;

public class ResponseArchivoInformeDetalladoVentasDescuento
{
    public string Guia { get; set; } = string.Empty;

    [Display(Name = "Valor transporte")]
    public decimal ValorTransporte { get; set; }

    [Display(Name = "Valor sobreflete")]
    public decimal ValorSobreflete { get; set; }

    [Display(Name = "Valor otros servicios")]
    public decimal ValorOtrosServicios { get; set; }

    [Display(Name = "Valor comercial")]
    public decimal ValorComercial { get; set; }

    [Display(Name = "Valor total")]
    public decimal ValorTotal { get; set; }

    [Display(Name = "Descuento flete")]
    public decimal DescuentoFlete { get; set; }

    [Display(Name = "Valor descuento flete")]
    public decimal ValorDescuentoFlete { get; set; }

    [Display(Name = "Descuento PEC")]
    public decimal DescuentoPEC { get; set; }

    [Display(Name = "Valor descuento PEC")]
    public decimal ValorDescuentoPEC { get; set; }

    [Display(Name = "Valor final")]
    public decimal ValorFinal { get; set; }

    public string Factura { get; set; } = string.Empty;

    [Display(Name = "Nombre remitente")]
    public string NombreRemitente { get; set; } = string.Empty;

    [Display(Name = "Cédula remitente")]
    public string CedulaRemitente { get; set; } = string.Empty;

    [Display(Name = "Dirección remitente")]
    public string DireccionRemitente { get; set; } = string.Empty;

    [Display(Name = "Teléfono remitente")]
    public string TelefonoRemitente { get; set; } = string.Empty;

    [Display(Name = "Nombre destinatario")]
    public string NombreDestinatario { get; set; } = string.Empty;

    [Display(Name = "Cédula destinatario")]
    public string CedulaDestinatario { get; set; } = string.Empty;

    [Display(Name = "Dirección destinatario")]
    public string DireccionDestinatario { get; set; } = string.Empty;

    [Display(Name = "Teléfono destinatario")]
    public string TelefonoDestinatario { get; set; } = string.Empty;

    public DateTime? Fecha { get; set; }

    [Display(Name = "Fecha entrega")]
    public DateTime? FechaEntrega { get; set; }

    [Display(Name = "Forma pago")]
    public string FormaPago { get; set; } = string.Empty;

    [Display(Name = "Tipo servicio")]
    public string TipoServicio { get; set; } = string.Empty;

    [Display(Name = "Id centro servicio origen")]
    public long? IdCentroServicioOrigen { get; set; }

    [Display(Name = "Regional origen")]
    public string RegionalOrigen { get; set; } = string.Empty;

    [Display(Name = "Id convenio")]
    public long? IdConvenio { get; set; }

    [Display(Name = "Contra pago")]
    public string ContraPago { get; set; } = string.Empty;
}
