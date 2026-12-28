using _6.CajaInterTransversal.Enumerables;

namespace _6.CajaInterTransversal.Reportes;

public sealed record ColumnaExcel<T>(
    string Encabezado,
    Func<T, object?> Valor,
    EnumFormatoCeldaExcel Formato = EnumFormatoCeldaExcel.Texto,
    int AnchoCaracteres = 15);
