using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Reportes;

namespace _6.CajaInterTransversal.Reportes.Definiciones;

public static class DefinicionInformeDescuentoCliente
{
    private static readonly ColumnaExcel<ResponseInformeDescuentoCliente>[] Columnas =
    [
        new("Nombre de Cliente", r => r.NombreCliente, AnchoCaracteres: 35),
        new("Número de Identificación", r => r.NumeroDocumento, AnchoCaracteres: 20),
        new("Número de Movilizados", r => r.NumeroMovilizados, EnumFormatoCeldaExcel.Entero, 14),
        new("Número de Movilizados Interpay", r => r.MovilizadosInterPay, EnumFormatoCeldaExcel.Entero, 18),
        new("Descuento Pago en Casa", r => r.DescuentoPagoEnCasa, EnumFormatoCeldaExcel.Porcentaje, 14),
        new("Descuento en Flete", r => r.DescuentoFlete, EnumFormatoCeldaExcel.Porcentaje, 14),
        new("Tipo de Descuento", r => r.TipoDescuento, AnchoCaracteres: 50),
        new("Rango de Descuento", r => r.RangoDescuento, AnchoCaracteres: 25),
        new("Fecha Inicial Descuento", r => r.FechaInicialDescuento, EnumFormatoCeldaExcel.Fecha, 22),
        new("Fecha Final Descuento", r => r.FechaFinalDescuento, EnumFormatoCeldaExcel.Fecha, 22),
        new("Estado", r => r.Estado, AnchoCaracteres: 15)
    ];

    public static DefinicionReporteExcel<ResponseInformeDescuentoCliente> Crear()
    {
        MetadataReporteInformeExcel metadata = CatalogoReportesInformeExcel.Obtener(EnumTipoReporteInformeExcel.InformeDescuentoCliente);
        return new DefinicionReporteExcel<ResponseInformeDescuentoCliente>(metadata.Titulo, metadata.NombreHoja, Columnas);
    }
}
