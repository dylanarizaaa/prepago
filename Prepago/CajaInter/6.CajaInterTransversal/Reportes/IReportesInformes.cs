using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Reportes.Definiciones;

namespace _6.CajaInterTransversal.Reportes;

public interface IReportesInformes
{
    byte[] Generar(EnumTipoReporteInformeExcel tipo, object registros, DateTime fechaInicio, DateTime fechaFinal, string usuario);
}
