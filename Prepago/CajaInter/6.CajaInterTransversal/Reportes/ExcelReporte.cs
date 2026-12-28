using _6.CajaInterTransversal.Entidades.EstilosReportes;
using _6.CajaInterTransversal.Enumerables;
using NPOI.POIFS.Crypt;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;

namespace _6.CajaInterTransversal.Reportes;

public class ExcelReporte : IExcelReporte
{
    private const int AnchoMaximoCaracteres = 50;

    public byte[] Generar<T>(DefinicionReporteExcel<T> definicion, IEnumerable<T> registros, DateTime fechaInicio, DateTime fechaFinal, string usuario)
    {
        XSSFWorkbook workbook = new();
        XSSFSheet worksheet = (XSSFSheet)workbook.CreateSheet(definicion.NombreHoja);
        EstilosExcel estilos = ConstruirEstilos(workbook);

        DibujarCabecera(worksheet, definicion.Titulo, fechaInicio, fechaFinal, definicion.Columnas.Length, estilos);
        DibujarTablaDatos(worksheet, definicion.Columnas, registros, estilos);
        AjustarAnchoColumnas(worksheet, definicion.Columnas);

        return GenerarExcelEncriptado(workbook, $"{usuario}*");
    }

    private static void DibujarCabecera(
        XSSFSheet worksheet,
        string titulo,
        DateTime fechaInicio,
        DateTime fechaFinal,
        int cantidadColumnas,
        EstilosExcel estilos)
    {
        int ultimaColumna = cantidadColumnas - 1;

        CrearCelda(worksheet, 0, 0, titulo, estilos.Titulo);
        worksheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, ultimaColumna));

        CrearCelda(worksheet, 1, 0, $"Período: {fechaInicio:dd/MM/yyyy} - {fechaFinal:dd/MM/yyyy}", estilos.Normal);
        worksheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, ultimaColumna));
    }

    private static void DibujarTablaDatos<T>(
        XSSFSheet worksheet,
        ColumnaExcel<T>[] columnas,
        IEnumerable<T> registros,
        EstilosExcel estilos)
    {
        const int filaEncabezado = 3;

        for (int col = 0; col < columnas.Length; col++)
        {
            CrearCelda(worksheet, filaEncabezado, col, columnas[col].Encabezado, estilos.Encabezado);
        }

        int filaActual = filaEncabezado + 1;
        foreach (T registro in registros)
        {
            IRow fila = worksheet.CreateRow(filaActual);

            for (int col = 0; col < columnas.Length; col++)
            {
                object? valor = columnas[col].Valor(registro);
                ICell celda = fila.CreateCell(col);
                AsignarValorCelda(celda, valor, columnas[col].Formato, estilos);
            }

            filaActual++;
        }
    }

    private static void AsignarValorCelda(ICell celda, object? valor, EnumFormatoCeldaExcel formato, EstilosExcel estilos)
    {
        if (valor is null)
        {
            celda.SetCellValue(string.Empty);
            celda.CellStyle = estilos.Normal;
            return;
        }

        switch (formato)
        {
            case EnumFormatoCeldaExcel.Moneda when valor is decimal d:
                celda.SetCellValue((double)d);
                celda.CellStyle = estilos.Moneda;
                break;
            case EnumFormatoCeldaExcel.Moneda when valor is double dbl:
                celda.SetCellValue(dbl);
                celda.CellStyle = estilos.Moneda;
                break;
            case EnumFormatoCeldaExcel.Porcentaje when valor is decimal porcentaje:
                celda.SetCellValue((double)porcentaje / 100);
                celda.CellStyle = estilos.Porcentaje;
                break;
            case EnumFormatoCeldaExcel.Porcentaje when valor is double porcentajeDbl:
                celda.SetCellValue(porcentajeDbl / 100);
                celda.CellStyle = estilos.Porcentaje;
                break;
            case EnumFormatoCeldaExcel.Entero when valor is int entero:
                celda.SetCellValue(entero);
                celda.CellStyle = estilos.Normal;
                break;
            case EnumFormatoCeldaExcel.Entero when valor is long largo:
                celda.SetCellValue(largo);
                celda.CellStyle = estilos.Normal;
                break;
            case EnumFormatoCeldaExcel.Fecha when valor is DateTime fecha:
                celda.SetCellValue(fecha);
                celda.CellStyle = estilos.Fecha;
                break;
            default:
                celda.SetCellValue(valor.ToString() ?? string.Empty);
                celda.CellStyle = estilos.Normal;
                break;
        }
    }

    private static void AjustarAnchoColumnas<T>(XSSFSheet worksheet, ColumnaExcel<T>[] columnas)
    {
        for (int col = 0; col < columnas.Length; col++)
        {
            int anchoCaracteres = Math.Clamp(columnas[col].AnchoCaracteres, 8, AnchoMaximoCaracteres);
            worksheet.SetColumnWidth(col, anchoCaracteres * 256);
        }
    }

    private static byte[] GenerarExcelEncriptado(XSSFWorkbook workbook, string password)
    {
        byte[] contenidoLimpio;
        using (MemoryStream tempStream = new())
        {
            workbook.Write(tempStream, false);
            contenidoLimpio = tempStream.ToArray();
        }

        using MemoryStream msCifrado = new();
        POIFSFileSystem fs = new();

        EncryptionInfo info = new(EncryptionMode.Standard);
        Encryptor enc = info.Encryptor;
        enc.ConfirmPassword(password);

        using (Stream os = enc.GetDataStream(fs))
        {
            os.Write(contenidoLimpio, 0, contenidoLimpio.Length);
        }

        fs.WriteFileSystem(msCifrado);
        return msCifrado.ToArray();
    }

    private static EstilosExcel ConstruirEstilos(XSSFWorkbook workbook)
    {
        EstilosExcel estilos = new();

        IFont fontTitulo = workbook.CreateFont();
        fontTitulo.IsBold = true;

        IDataFormat format = workbook.CreateDataFormat();

        estilos.Titulo = workbook.CreateCellStyle();
        estilos.Titulo.Alignment = HorizontalAlignment.Center;
        estilos.Titulo.VerticalAlignment = VerticalAlignment.Center;
        estilos.Titulo.SetFont(fontTitulo);

        estilos.Encabezado = workbook.CreateCellStyle();
        estilos.Encabezado.Alignment = HorizontalAlignment.Center;
        estilos.Encabezado.VerticalAlignment = VerticalAlignment.Center;
        estilos.Encabezado.SetFont(fontTitulo);
        estilos.Encabezado.BorderTop = BorderStyle.Thin;
        estilos.Encabezado.BorderBottom = BorderStyle.Thin;
        estilos.Encabezado.BorderLeft = BorderStyle.Thin;
        estilos.Encabezado.BorderRight = BorderStyle.Thin;
        estilos.Encabezado.WrapText = true;

        estilos.Normal = workbook.CreateCellStyle();
        estilos.Normal.BorderTop = BorderStyle.Thin;
        estilos.Normal.BorderBottom = BorderStyle.Thin;
        estilos.Normal.BorderLeft = BorderStyle.Thin;
        estilos.Normal.BorderRight = BorderStyle.Thin;

        estilos.Moneda = workbook.CreateCellStyle();
        estilos.Moneda.CloneStyleFrom(estilos.Normal);
        estilos.Moneda.DataFormat = format.GetFormat("#,##0.00");

        estilos.Porcentaje = workbook.CreateCellStyle();
        estilos.Porcentaje.CloneStyleFrom(estilos.Normal);
        estilos.Porcentaje.DataFormat = format.GetFormat("0.00%");

        estilos.Fecha = workbook.CreateCellStyle();
        estilos.Fecha.CloneStyleFrom(estilos.Normal);
        estilos.Fecha.DataFormat = format.GetFormat("dd/mm/yyyy");

        return estilos;
    }

    private static void CrearCelda(XSSFSheet sheet, int rowIndex, int colIndex, string value, ICellStyle style)
    {
        IRow row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
        ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
        cell.SetCellValue(value);
        cell.CellStyle = style;
    }
}
