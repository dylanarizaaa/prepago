using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Reportes.Definiciones;

namespace _6.CajaInterTransversal.Reportes;

public class ReportesInformes(IExcelReporte exel) : IReportesInformes
{
    public byte[] Generar(EnumTipoReporteInformeExcel tipo, object registros, DateTime fechaInicio, DateTime fechaFinal, string usuario)
    {
        if (tipo == EnumTipoReporteInformeExcel.InformeDetalladoVentasDescuento)
        {
            return exel.Generar(DefinicionInformeDetalladoVentasDescuento.Crear(), (IEnumerable<ResponseInformeDetalladoVentasDescuento>)registros, fechaInicio, fechaFinal, usuario);
        }
        if (tipo == EnumTipoReporteInformeExcel.InformeDescuentoCliente)
        {
            return exel.Generar(DefinicionInformeDescuentoCliente.Crear(), (IEnumerable<ResponseInformeDescuentoCliente>)registros, fechaInicio, fechaFinal, usuario);
        }
        throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de reporte Excel no soportado.");
    }
}
