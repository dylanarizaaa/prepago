using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Reportes.Definiciones;

public static class DefinicionInformeDetalladoVentasDescuento
{
    private static readonly ColumnaExcel<ResponseInformeDetalladoVentasDescuento>[] Columnas =
    [
        new("# de Guía", r => r.Guia),
        new("Valor del Transporte", r => r.ValorTransporte, EnumFormatoCeldaExcel.Moneda),
        new("Valor del Sobreflete", r => r.ValorSobreflete, EnumFormatoCeldaExcel.Moneda),
        new("Valor de Otros Servicios", r => r.ValorOtrosServicios, EnumFormatoCeldaExcel.Moneda),
        new("Valor Comercial", r => r.ValorComercial, EnumFormatoCeldaExcel.Moneda),
        new("Valor Total", r => r.ValorTotal, EnumFormatoCeldaExcel.Moneda),
        new("% de Descuento Flete", r => r.DescuentoFlete, EnumFormatoCeldaExcel.Porcentaje),
        new("Valor del Descuento Flete", r => r.ValorDescuentoFlete, EnumFormatoCeldaExcel.Moneda),
        new("% de Descuento Pago en Casa", r => r.DescuentoPEC, EnumFormatoCeldaExcel.Porcentaje),
        new("Valor de Descuento Pago en Casa", r => r.ValorDescuentoPEC, EnumFormatoCeldaExcel.Moneda),
        new("Valor Final", r => r.ValorFinal, EnumFormatoCeldaExcel.Moneda),
        new("# de Factura", r => r.Factura),
        new("Nombre Remitente", r => r.NombreRemitente),
        new("Cédula Remitente", r => r.CedulaRemitente),
        new("Dirección Remitente", r => r.DireccionRemitente),
        new("Teléfono Remitente", r => r.TelefonoRemitente),
        new("Nombre Destinatario", r => r.NombreDestinatario),
        new("Cédula Destinatario", r => r.CedulaDestinatario),
        new("Dirección Destinatario", r => r.DireccionDestinatario),
        new("Teléfono Destinatario", r => r.TelefonoDestinatario),
        new("Fecha de Venta", r => r.Fecha, EnumFormatoCeldaExcel.Fecha),
        new("Fecha de Entrega", r => r.FechaEntrega, EnumFormatoCeldaExcel.Fecha),
        new("Forma Pago", r => r.FormaPago),
        new("Regional Origen", r => r.RegionalOrigen),
        new("Id Convenio", r => r.IdConvenio, EnumFormatoCeldaExcel.Entero),
        new("Id Centro Servicio Origen", r => r.IdCentroServicioOrigen, EnumFormatoCeldaExcel.Entero),
        new("Tipo Servicio", r => r.TipoServicio),
        new("Contra Pago", r => r.ContraPago)
    ];

    public static DefinicionReporteExcel<ResponseInformeDetalladoVentasDescuento> Crear()
    {
        MetadataReporteInformeExcel metadata = CatalogoReportesInformeExcel.Obtener(EnumTipoReporteInformeExcel.InformeDetalladoVentasDescuento);
        return new DefinicionReporteExcel<ResponseInformeDetalladoVentasDescuento>(metadata.Titulo, metadata.NombreHoja, Columnas);
    }
}
