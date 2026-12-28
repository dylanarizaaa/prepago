namespace _6.CajaInterTransversal.Reportes;

public interface IExcelReporte
{
    byte[] Generar<T>(DefinicionReporteExcel<T> definicion, IEnumerable<T> registros, DateTime fechaInicio, DateTime fechaFinal, string usuario);
}
