using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Reportes;

public record MetadataReporteInformeExcel(
    string Titulo,
    string PrefijoArchivo,
    string NombreHoja);

public static class CatalogoReportesInformeExcel
{
    private static readonly Dictionary<EnumTipoReporteInformeExcel, MetadataReporteInformeExcel> Catalogo = new()
    {
        [EnumTipoReporteInformeExcel.InformeDetalladoVentasDescuento] = new(
            Titulo: "Informe Detallado De Ventas Con Descuento Inter Pay",
            PrefijoArchivo: "InformeDetalladoVentas_",
            NombreHoja: "Informe"),

        [EnumTipoReporteInformeExcel.InformeDescuentoCliente] = new(
            Titulo: "Informe Descuento Por Cliente Inter Pay",
            PrefijoArchivo: "InformeDescuentoCliente_",
            NombreHoja: "Informe")
    };

    public static MetadataReporteInformeExcel Obtener(EnumTipoReporteInformeExcel tipo) => Catalogo[tipo];
}
