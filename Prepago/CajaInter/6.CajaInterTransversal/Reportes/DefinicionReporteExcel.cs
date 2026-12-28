namespace _6.CajaInterTransversal.Reportes;

public sealed record DefinicionReporteExcel<T>(
    string Titulo,
    string NombreHoja,
    ColumnaExcel<T>[] Columnas);
