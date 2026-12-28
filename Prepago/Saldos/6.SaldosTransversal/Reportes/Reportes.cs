using _2.SaldosContratosDatos.ModelosPrepago;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Entidades.EstilosReportes;
using _6.SaldosTransversal.Enumerables;
using _6.SaldosTransversal.Extensiones;
using NPOI.POIFS.Crypt;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using System.Globalization;
using System.Text;

namespace _6.SaldosTransversal.Reportes
{
    public class Reportes : IReportes
    {
        #region ReporteExcelMovimientos
        public byte[] GenerarExcelMovimientos(List<Movimientos> movimientos, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento)
        {
            XSSFWorkbook workbook = new();
            XSSFSheet worksheet = (XSSFSheet)workbook.CreateSheet("Movimientos");

            // 1. Inicializamos los estilos una sola vez
            EstilosExcel estilos = ConstruirEstilos(workbook);

            // 2. Dibujamos el contenido
            DibujarCabeceraExcel(worksheet, request, dataCliente, saldoDisponible, datosDescuento, estilos);
            DibujarTablaMovimientosExcel(worksheet, movimientos, request, estilos);

            // 3. Auto-ajustar todas las columnas (En NPOI se hace columna por columna)
            worksheet.SetColumnWidth(0, 25 * 256); // Movimiento
            worksheet.SetColumnWidth(1, 18 * 256); // Fecha
            worksheet.SetColumnWidth(2, 20 * 256); // Guía
            worksheet.SetColumnWidth(3, 15 * 256); // Valor
            worksheet.SetColumnWidth(4, 15 * 256); // Estado
            worksheet.SetColumnWidth(5, 25 * 256); // ID Transacción

            // 4. Aplicar protección por contraseña (Encriptación real OLE2)
            string documentoIdentidad = dataCliente.CppNumeroDocumento ?? string.Empty;
            string password = documentoIdentidad.Length >= 4 ? documentoIdentidad[^4..] : documentoIdentidad;

            if (!string.IsNullOrEmpty(password))
            {
                return GenerarExcelEncriptado(workbook, password);
            }

            // Si no hay contraseña, se devuelve el archivo limpio
            using MemoryStream stream = new();
            workbook.Write(stream, false);
            return stream.ToArray();
        }

        private static void DibujarCabeceraExcel(XSSFSheet worksheet, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento, EstilosExcel estilos)
        {
            string nombreCompleto = $"{dataCliente.CppPrimerNombre} {dataCliente.CppSegundoNombre} {dataCliente.CppPrimerApellido} {dataCliente.CppSegundoApellido}".Replace("  ", " ").Trim();
            nombreCompleto = string.IsNullOrEmpty(nombreCompleto) ? "Usuario" : nombreCompleto;

            // Título Principal (Filas 0 y 1, Columnas 0 a 5)
            CrearCelda(worksheet, 0, 0, "Reporte de movimientos Inter Pay", estilos.Titulo);
            worksheet.AddMergedRegion(new CellRangeAddress(0, 1, 0, 5));

            // Etiquetas (Fila 2)
            CrearCelda(worksheet, 2, 0, "Fecha de corte", estilos.Encabezado);
            CrearCelda(worksheet, 2, 1, "Nombre", estilos.Encabezado);
            CrearCelda(worksheet, 2, 2, "Celular", estilos.Encabezado);
            CrearCelda(worksheet, 2, 3, "Correo", estilos.Encabezado);
            CrearCelda(worksheet, 2, 4, "Saldo disponible", estilos.Encabezado);

            // Valores (Alineados verticalmente combinando Filas 3 y 4)
            CrearCelda(worksheet, 3, 0, $"{request.FechaInicio:dd/MMM/yyyy} - {request.FechaFinal:dd/MMM/yyyy}", estilos.ValorCentrado);
            worksheet.AddMergedRegion(new CellRangeAddress(3, 4, 0, 0));

            CrearCelda(worksheet, 3, 1, nombreCompleto, estilos.ValorCentrado);
            worksheet.AddMergedRegion(new CellRangeAddress(3, 4, 1, 1));

            CrearCelda(worksheet, 3, 2, dataCliente.CppNumeroCelular ?? "No registra", estilos.ValorCentrado);
            worksheet.AddMergedRegion(new CellRangeAddress(3, 4, 2, 2));

            CrearCelda(worksheet, 3, 3, dataCliente.CppCorreoElectronico ?? "No registra", estilos.ValorCentrado);
            worksheet.AddMergedRegion(new CellRangeAddress(3, 4, 3, 3));

            CrearCeldaNumerica(worksheet, 3, 4, (double)saldoDisponible, estilos.Moneda);
            worksheet.AddMergedRegion(new CellRangeAddress(3, 4, 4, 4));

            // Columna de Descuentos (Fila 2 a 4, Columna 5)
            string textoDescuentos = string.Empty;
            if (datosDescuento?.Descuento?.Conceptos != null && datosDescuento.Descuento.Conceptos.Count > 0)
            {
                List<string> lineasDescuento = [];
                foreach (ResponseDetalleConcepto concepto in datosDescuento.Descuento.Conceptos)
                {
                    lineasDescuento.Add($"Tienes un {concepto.Porcentaje:0.##}% de dt. En tus {concepto.NombreConcepto}");
                }
                textoDescuentos = string.Join("\n", lineasDescuento);
            }
            CrearCelda(worksheet, 2, 5, textoDescuentos, estilos.Descuento);
            worksheet.AddMergedRegion(new CellRangeAddress(2, 4, 5, 5));

            // Aplicamos los bordes al bloque de cabecera usando una utilidad para rangos combinados
            AplicarBordesRango(worksheet, 2, 4, 0, 5);
        }

        private static void DibujarTablaMovimientosExcel(XSSFSheet worksheet, List<Movimientos> movimientos, RequestConsultarMovimientos request, EstilosExcel estilos)
        {
            // Subtítulo (Fila 6)
            int filaActual = 6;
            CrearCelda(worksheet, filaActual, 0, $"Movimientos registrados en tu cuenta Inter Pay entre el {request.FechaInicio:dd/MM/yyyy} y el {request.FechaFinal:dd/MM/yyyy}", estilos.Normal);
            worksheet.AddMergedRegion(new CellRangeAddress(filaActual, filaActual, 0, 5));

            // Encabezados de Tabla Principal (Fila 7)
            filaActual++;
            CrearCelda(worksheet, filaActual, 0, "Movimiento", estilos.Encabezado);
            CrearCelda(worksheet, filaActual, 1, "Fecha", estilos.Encabezado);
            CrearCelda(worksheet, filaActual, 2, "Guía", estilos.Encabezado);
            CrearCelda(worksheet, filaActual, 3, "Valor", estilos.Encabezado);
            CrearCelda(worksheet, filaActual, 4, "Estado", estilos.Encabezado);
            CrearCelda(worksheet, filaActual, 5, "ID Transaccion", estilos.Encabezado);

            // Poblado de datos
            filaActual++;
            int filaInicioTabla = filaActual;

            foreach (Movimientos mov in movimientos)
            {
                DetallePago? detalleGuia = mov.DetallePago?.FirstOrDefault(d => d.T != null && d.T.Contains("Guia", StringComparison.OrdinalIgnoreCase));
                string guia = detalleGuia != null && detalleGuia.V != null ? detalleGuia.V : "No aplica";

                IRow filaNueva = worksheet.CreateRow(filaActual);

                CrearCeldaEnFila(filaNueva, 0, mov.TipoMovimiento ?? "", estilos.Normal);
                CrearCeldaEnFila(filaNueva, 1, mov.Fecha.ToString("dd/MM/yyyy HH:mm"), estilos.Normal);
                CrearCeldaEnFila(filaNueva, 2, guia, estilos.Normal);
                CrearCeldaNumericaEnFila(filaNueva, 3, (double)mov.Valor, estilos.Moneda);
                CrearCeldaEnFila(filaNueva, 4, mov.EstadoMOvimiento ?? "", estilos.Normal);
                CrearCeldaEnFila(filaNueva, 5, mov.IdTransaccion ?? "", estilos.Normal);

                filaActual++;
            }
        }

        private static byte[] GenerarExcelEncriptado(XSSFWorkbook workbook, string password)
        {
            // 1. Convertir el archivo Excel a bytes puros
            byte[] contenidoLimpio;
            using (MemoryStream tempStream = new())
            {
                workbook.Write(tempStream, false);
                contenidoLimpio = tempStream.ToArray();
            }

            // 2. Crear el contenedor encriptado OLE2 y sellarlo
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

        private static void CrearCelda(XSSFSheet sheet, int rowIndex, int colIndex, string value, ICellStyle style)
        {
            IRow row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
            cell.SetCellValue(value);
            cell.CellStyle = style;
        }

        private static void CrearCeldaNumerica(XSSFSheet sheet, int rowIndex, int colIndex, double value, ICellStyle style)
        {
            IRow row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);
            ICell cell = row.GetCell(colIndex) ?? row.CreateCell(colIndex);
            cell.SetCellValue(value);
            cell.CellStyle = style;
        }

        private static void AplicarBordesRango(XSSFSheet sheet, int startRow, int endRow, int startCol, int endCol)
        {
            CellRangeAddress region = new(startRow, endRow, startCol, endCol);
            RegionUtil.SetBorderTop(BorderStyle.Thin, region, sheet);
            RegionUtil.SetBorderBottom(BorderStyle.Thin, region, sheet);
            RegionUtil.SetBorderLeft(BorderStyle.Thin, region, sheet);
            RegionUtil.SetBorderRight(BorderStyle.Thin, region, sheet);
        }

        private static void CrearCeldaEnFila(IRow row, int colIndex, string value, ICellStyle style)
        {
            ICell cell = row.CreateCell(colIndex);
            cell.SetCellValue(value);
            cell.CellStyle = style;
        }

        private static void CrearCeldaNumericaEnFila(IRow row, int colIndex, double value, ICellStyle style)
        {
            ICell cell = row.CreateCell(colIndex);
            cell.SetCellValue(value);
            cell.CellStyle = style;
        }

        private static EstilosExcel ConstruirEstilos(XSSFWorkbook workbook)
        {
            EstilosExcel estilos = new();
            IFont fontBold = workbook.CreateFont();
            fontBold.IsBold = true;

            IDataFormat format = workbook.CreateDataFormat();

            // Titulo Principal
            estilos.Titulo = workbook.CreateCellStyle();
            estilos.Titulo.Alignment = HorizontalAlignment.Center;
            estilos.Titulo.VerticalAlignment = VerticalAlignment.Center;
            estilos.Titulo.SetFont(fontBold);

            // Encabezados de Tabla
            estilos.Encabezado = workbook.CreateCellStyle();
            estilos.Encabezado.Alignment = HorizontalAlignment.Center;
            estilos.Encabezado.VerticalAlignment = VerticalAlignment.Center;
            estilos.Encabezado.SetFont(fontBold);
            estilos.Encabezado.BorderTop = BorderStyle.Thin;
            estilos.Encabezado.BorderBottom = BorderStyle.Thin;
            estilos.Encabezado.BorderLeft = BorderStyle.Thin;
            estilos.Encabezado.BorderRight = BorderStyle.Thin;

            // Valores normales
            estilos.Normal = workbook.CreateCellStyle();
            estilos.Normal.BorderTop = BorderStyle.Thin;
            estilos.Normal.BorderBottom = BorderStyle.Thin;
            estilos.Normal.BorderLeft = BorderStyle.Thin;
            estilos.Normal.BorderRight = BorderStyle.Thin;

            // Valores centrados (Cabecera)
            estilos.ValorCentrado = workbook.CreateCellStyle();
            estilos.ValorCentrado.Alignment = HorizontalAlignment.Center;
            estilos.ValorCentrado.VerticalAlignment = VerticalAlignment.Center;
            estilos.ValorCentrado.BorderTop = BorderStyle.Thin;
            estilos.ValorCentrado.BorderBottom = BorderStyle.Thin;
            estilos.ValorCentrado.BorderLeft = BorderStyle.Thin;
            estilos.ValorCentrado.BorderRight = BorderStyle.Thin;

            // Moneda
            estilos.Moneda = workbook.CreateCellStyle();
            estilos.Moneda.DataFormat = format.GetFormat("$ #,##0");
            estilos.Moneda.VerticalAlignment = VerticalAlignment.Center;
            estilos.Moneda.BorderTop = BorderStyle.Thin;
            estilos.Moneda.BorderBottom = BorderStyle.Thin;
            estilos.Moneda.BorderLeft = BorderStyle.Thin;
            estilos.Moneda.BorderRight = BorderStyle.Thin;

            // Descuento (Wrap Text)
            estilos.Descuento = workbook.CreateCellStyle();
            estilos.Descuento.Alignment = HorizontalAlignment.Center;
            estilos.Descuento.VerticalAlignment = VerticalAlignment.Center;
            estilos.Descuento.WrapText = true;
            estilos.Descuento.BorderTop = BorderStyle.Thin;
            estilos.Descuento.BorderBottom = BorderStyle.Thin;
            estilos.Descuento.BorderLeft = BorderStyle.Thin;
            estilos.Descuento.BorderRight = BorderStyle.Thin;

            return estilos;
        }
        #endregion

        #region ReportePdfMovimientos
        private static readonly NumberFormatInfo _formatoPesos = ObtenerFormatoPesos();

        public byte[] GenerarPdfMovimientos(List<Movimientos> movimientos, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento, byte[] logoBytes)
        {
            ConfigurarProveedorFuentes();

            PdfDocument document = new();
            document.Info.Title = "Reporte de Movimientos";

            using (ContextoGeneracionPdf contexto = new(document, 280))
            {
                DibujarEncabezadoYLogo(contexto, logoBytes);
                DibujarDatosCliente(contexto, request, dataCliente, saldoDisponible, datosDescuento);
                DibujarTablaMovimientos(contexto, movimientos);
                contexto.CerrarGraficos();
                AgregarPaginacionYFooter(document, contexto.Estilos);
            }

            ConfigurarSeguridadPdf(document, dataCliente);

            using MemoryStream stream = new();
            document.Save(stream, false);
            return stream.ToArray();
        }

        private static void ConfigurarProveedorFuentes()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            GlobalFontSettings.FontResolver ??= new ResolutorFuentesExtension();
        }

        private static void DibujarEncabezadoYLogo(ContextoGeneracionPdf contexto, byte[] logoBytes)
        {
            XFont fuenteLogo = contexto.Estilos.Fuente(EnumReportesTipoLetra.LogoInterPay);
            XBrush colorLogo = contexto.Estilos.Pincel(EnumReportesColores.MarcaPrincipal);

            if (logoBytes != null && logoBytes.Length > 0)
            {
                try
                {
                    using MemoryStream logoStream = new(logoBytes);
                    XImage logoImage = XImage.FromStream(logoStream);
                    contexto.GraficosActuales.DrawImage(logoImage, 40, 20, 150, 35);
                    contexto.GraficosActuales.DrawString("Inter Pay", fuenteLogo, colorLogo, new XRect(40, 60, 100, 15), XStringFormats.TopLeft);
                }
                catch
                {
                    contexto.GraficosActuales.DrawString("Inter Pay", fuenteLogo, colorLogo, new XRect(40, 45, 71, 15), XStringFormats.TopLeft);
                }
            }
            else
            {
                contexto.GraficosActuales.DrawString("Inter Pay", fuenteLogo, colorLogo, new XRect(40, 45, 71, 15), XStringFormats.TopLeft);
            }

            contexto.GraficosActuales.DrawString("Reporte de movimientos Inter Pay",
                           contexto.Estilos.Fuente(EnumReportesTipoLetra.TituloPrincipal),
                           contexto.Estilos.Pincel(EnumReportesColores.TextoPrincipal),
                           new XRect(40, 110, contexto.Estilos.AnchoPagina, contexto.Estilos.AltoPagina), XStringFormats.TopLeft);
        }

        private static void DibujarDatosCliente(ContextoGeneracionPdf contexto, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento)
        {
            string nombreCompleto = string.Join(" ", new[]
            {
                dataCliente.CppPrimerNombre,
                dataCliente.CppSegundoNombre,
                dataCliente.CppPrimerApellido,
                dataCliente.CppSegundoApellido
            }.Where(s => !string.IsNullOrWhiteSpace(s)));

            nombreCompleto = string.IsNullOrEmpty(nombreCompleto) ? "Usuario" : nombreCompleto;

            int inicioXIzquierda = 40;
            int inicioYIzquierda = 160;

            int anchoSubBloque = 135;
            int altoSubBloque = 30;
            int gapEntreEtiquetaYValor = 4;
            int saltoYValor = 12 + gapEntreEtiquetaYValor;

            int gapEntreColumnas = 16;
            int gapEntreFilas = 16;

            int columna1X = inicioXIzquierda;
            int columna2X = inicioXIzquierda + anchoSubBloque + gapEntreColumnas;

            int fila1EtiquetasY = inicioYIzquierda;
            int fila1ValoresY = fila1EtiquetasY + saltoYValor;

            int fila2EtiquetasY = fila1EtiquetasY + altoSubBloque + gapEntreFilas;
            int fila2ValoresY = fila2EtiquetasY + saltoYValor;

            int inicioYDerecha = 110;
            int anchoContenedorDerecho = 224;
            double inicioXDerecha = contexto.Estilos.AnchoPagina - 40 - anchoContenedorDerecho;

            int altoBloqueSaldo = 38;
            int gapHaciaDescuentos = 45;

            int saldoTituloY = inicioYDerecha;
            int saldoMontoY = saldoTituloY + saltoYValor;

            int descuentosY = inicioYDerecha + altoBloqueSaldo + gapHaciaDescuentos;

            XFont fuenteEtiqueta = contexto.Estilos.Fuente(EnumReportesTipoLetra.EtiquetaPrincipal);
            XFont fuenteValor = contexto.Estilos.Fuente(EnumReportesTipoLetra.EtiquetaValor);
            XFont fuenteEtiquetaSaldo = contexto.Estilos.Fuente(EnumReportesTipoLetra.EtiquetaSaldo);
            XFont fuenteEtiquetaDescuento = contexto.Estilos.Fuente(EnumReportesTipoLetra.EtiquetaDescuento);
            XFont fuenteSaldo = contexto.Estilos.Fuente(EnumReportesTipoLetra.Saldo);

            XBrush colorEtiqueta = contexto.Estilos.Pincel(EnumReportesColores.TextoSecundario);
            XBrush colorValor = contexto.Estilos.Pincel(EnumReportesColores.TextoFuerte);

            contexto.GraficosActuales.DrawString("Fecha de corte:", fuenteEtiqueta, colorEtiqueta, columna1X, fila1EtiquetasY);
            contexto.GraficosActuales.DrawString($"{request.FechaInicio:dd/MM/yyyy} - {request.FechaFinal:dd/MM/yyyy}", fuenteValor, colorValor, columna1X, fila1ValoresY);

            contexto.GraficosActuales.DrawString("Nombre:", fuenteEtiqueta, colorEtiqueta, columna1X, fila2EtiquetasY);

            double anchoNombre = contexto.GraficosActuales.MeasureString(nombreCompleto, fuenteValor).Width;
            int offsetNombreY = 0;

            if (anchoNombre > anchoSubBloque)
            {
                List<string> lineasNombre = DividirTextoEnLineas(nombreCompleto, 18, 2);

                contexto.GraficosActuales.DrawString(lineasNombre[0], fuenteValor, colorValor, columna1X, fila2ValoresY);
                if (lineasNombre.Count > 1)
                {
                    contexto.GraficosActuales.DrawString(lineasNombre[1], fuenteValor, colorValor, columna1X, fila2ValoresY + 14);
                    offsetNombreY = 14;
                }
            }
            else
            {
                contexto.GraficosActuales.DrawString(nombreCompleto, fuenteValor, colorValor, columna1X, fila2ValoresY);
            }

            int subtituloY = fila2ValoresY + 35 + offsetNombreY;

            contexto.GraficosActuales.DrawString("Celular:", fuenteEtiqueta, colorEtiqueta, columna2X, fila1EtiquetasY);
            contexto.GraficosActuales.DrawString(dataCliente.CppNumeroCelular ?? "No registra", fuenteValor, colorValor, columna2X, fila1ValoresY);

            contexto.GraficosActuales.DrawString("Correo electrónico:", fuenteEtiqueta, colorEtiqueta, columna2X, fila2EtiquetasY);

            string correo = dataCliente.CppCorreoElectronico ?? "No registra";
            if (contexto.GraficosActuales.MeasureString(correo, fuenteValor).Width > anchoSubBloque)
            {
                while (contexto.GraficosActuales.MeasureString(correo + "...", fuenteValor).Width > anchoSubBloque && correo.Length > 0)
                {
                    correo = correo[..^1];
                }
                correo += "...";
            }

            contexto.GraficosActuales.DrawString(correo, fuenteValor, colorValor, columna2X, fila2ValoresY);

            XRect cajaTituloSaldo = new(inicioXDerecha, saldoTituloY, anchoContenedorDerecho, 20);
            XRect cajaMontoSaldo = new(inicioXDerecha, saldoMontoY, anchoContenedorDerecho, 30);

            contexto.GraficosActuales.DrawString("Saldo disponible", fuenteEtiquetaSaldo, colorEtiqueta, cajaTituloSaldo, XStringFormats.TopRight);
            contexto.GraficosActuales.DrawString(saldoDisponible.ToString("C0", _formatoPesos), fuenteSaldo, colorValor, cajaMontoSaldo, XStringFormats.TopRight);

            int totalConceptos = (datosDescuento?.Descuento?.Conceptos != null) ? datosDescuento.Descuento.Conceptos.Count : 0;
            if (totalConceptos > 0)
            {
                XBrush colorAcento = contexto.Estilos.Pincel(EnumReportesColores.AcentoDescuento);

                for (int i = 0; i < totalConceptos; i++)
                {
                    ResponseDetalleConcepto concepto = datosDescuento!.Descuento.Conceptos[i];

                    int yActualDescuento = descuentosY + (i * 15);
                    XRect cajaDescuento = new(inicioXDerecha, yActualDescuento, anchoContenedorDerecho, 20);

                    string textoDescuento = $"Tienes {concepto.Porcentaje:0.##}% de dto. en tus {concepto.NombreConcepto}";
                    contexto.GraficosActuales.DrawString(textoDescuento, fuenteEtiquetaDescuento, colorAcento, cajaDescuento, XStringFormats.TopRight);
                }
            }

            string textoSubtitulo = $"Movimientos registrados en tu cuenta Inter Pay entre el {request.FechaInicio:dd/MM/yyyy} y el {request.FechaFinal:dd/MM/yyyy}";
            contexto.GraficosActuales.DrawString(textoSubtitulo, fuenteEtiqueta, colorEtiqueta, 40, subtituloY);
            contexto.EstablecerY(subtituloY + 12 + 32);
        }

        private static void DibujarTablaMovimientos(ContextoGeneracionPdf contexto, List<Movimientos> movimientos)
        {
            int inicioTablaY = contexto.YActual - 15;

            DibujarEncabezadosTabla(contexto);

            XFont fuenteResaltada = contexto.Estilos.Fuente(EnumReportesTipoLetra.CeldaResaltada);
            XFont fuenteNormal = contexto.Estilos.Fuente(EnumReportesTipoLetra.Normal);
            XBrush colorTexto = contexto.Estilos.Pincel(EnumReportesColores.TextoPrincipal);
            XPen lapizBorde = contexto.Estilos.Lapiz(EnumReportesColores.Bordes);

            foreach (Movimientos mov in movimientos)
            {
                int altoFila = 24;

                if (contexto.RequiereSaltoPagina(altoFila))
                {
                    contexto.GraficosActuales.DrawRoundedRectangle(lapizBorde, XBrushes.Transparent, EstilosPdf.MargenIzquierdo, inicioTablaY, contexto.Estilos.AnchoPagina - (EstilosPdf.MargenIzquierdo * 2), contexto.YActual - inicioTablaY, 10, 10);
                    contexto.GenerarNuevaPagina();
                    inicioTablaY = contexto.YActual - 15;
                    DibujarEncabezadosTabla(contexto);
                }

                DibujarFilaMovimiento(contexto, mov, altoFila, fuenteResaltada, fuenteNormal, colorTexto);

                contexto.GraficosActuales.DrawLine(lapizBorde, EstilosPdf.MargenIzquierdo, contexto.YActual + altoFila, contexto.Estilos.AnchoPagina - EstilosPdf.MargenDerecho, contexto.YActual + altoFila);

                contexto.AvanzarY(altoFila);
            }

            contexto.GraficosActuales.DrawRoundedRectangle(lapizBorde, XBrushes.Transparent, EstilosPdf.MargenIzquierdo, inicioTablaY, contexto.Estilos.AnchoPagina - (EstilosPdf.MargenIzquierdo * 2), contexto.YActual - inicioTablaY, 10, 10);
        }

        private static void DibujarEncabezadosTabla(ContextoGeneracionPdf contexto)
        {
            XBrush fondoEncabezado = contexto.Estilos.Pincel(EnumReportesColores.FondoEncabezado);
            XFont fuenteEncabezado = contexto.Estilos.Fuente(EnumReportesTipoLetra.EncabezadoTabla);
            XBrush colorTexto = contexto.Estilos.Pincel(EnumReportesColores.TextoPrincipal);

            int altoEncabezado = 25;
            int yRectangulo = contexto.YActual - 15;

            contexto.GraficosActuales.DrawRectangle(fondoEncabezado, EstilosPdf.MargenIzquierdo, yRectangulo, contexto.Estilos.AnchoPagina - (EstilosPdf.MargenIzquierdo * 2), altoEncabezado);

            foreach (DefinicionColumnaPdf col in contexto.Estilos.ColumnasTabla)
            {
                XRect rectColumna = new(col.InicioX, yRectangulo, col.Ancho, altoEncabezado);
                contexto.GraficosActuales.DrawString(col.Titulo, fuenteEncabezado, colorTexto, rectColumna, col.Alineacion);
            }

            contexto.AvanzarY(10);
        }

        private static void DibujarFilaMovimiento(ContextoGeneracionPdf contexto, Movimientos mov, int altoFila, XFont fuenteResaltada, XFont fuenteNormal, XBrush colorTexto)
        {
            List<DefinicionColumnaPdf> columnas = contexto.Estilos.ColumnasTabla;

            // 1. Movimiento
            DefinicionColumnaPdf colMovimiento = columnas[0];
            string movimientoOriginal = mov.TipoMovimiento ?? string.Empty;
            string movimientoParaDibujar = movimientoOriginal;

            double anchoMaximoPermitido = colMovimiento.Ancho - 15;

            if (contexto.GraficosActuales.MeasureString(movimientoOriginal, fuenteResaltada).Width > anchoMaximoPermitido)
            {
                while (contexto.GraficosActuales.MeasureString(movimientoParaDibujar + "...", fuenteResaltada).Width > anchoMaximoPermitido && movimientoParaDibujar.Length > 0)
                {
                    movimientoParaDibujar = movimientoParaDibujar[..^1];
                }
                movimientoParaDibujar += "...";
            }

            XRect rectMov = new(colMovimiento.InicioX, contexto.YActual, colMovimiento.Ancho, altoFila);
            contexto.GraficosActuales.DrawString(movimientoParaDibujar, fuenteResaltada, colorTexto, rectMov, colMovimiento.Alineacion);

            // 2. Fecha
            XRect rectFecha = new(columnas[1].InicioX, contexto.YActual, columnas[1].Ancho, altoFila);
            contexto.GraficosActuales.DrawString(mov.Fecha.ToString("dd/MM"), fuenteNormal, colorTexto, rectFecha, columnas[1].Alineacion);

            // 3. Guía
            DetallePago? detalleGuia = mov.DetallePago?.FirstOrDefault(d => d.T != null && d.T.Contains("Guia", StringComparison.OrdinalIgnoreCase));
            string guia = (detalleGuia != null && detalleGuia.V != null) ? detalleGuia.V : "No aplica";
            XRect rectGuia = new(columnas[2].InicioX, contexto.YActual, columnas[2].Ancho, altoFila);
            contexto.GraficosActuales.DrawString(guia, fuenteNormal, colorTexto, rectGuia, columnas[2].Alineacion);

            // 4. Valor
            string textoValor = mov.Valor.ToString("C0", _formatoPesos);
            if (mov.Valor >= 0)
            {
                textoValor = "  " + textoValor;
            }

            XRect rectValor = new(columnas[3].InicioX, contexto.YActual, columnas[3].Ancho, altoFila);
            contexto.GraficosActuales.DrawString(textoValor, fuenteNormal, colorTexto, rectValor, columnas[3].Alineacion);

            // 5. Estado
            XRect rectEstado = new(columnas[4].InicioX, contexto.YActual, columnas[4].Ancho, altoFila);
            contexto.GraficosActuales.DrawString(mov.EstadoMOvimiento ?? string.Empty, fuenteNormal, colorTexto, rectEstado, columnas[4].Alineacion);

            // 6. Transacción
            XRect rectTransaccion = new(columnas[5].InicioX, contexto.YActual, columnas[5].Ancho, altoFila);
            contexto.GraficosActuales.DrawString(mov.IdTransaccion ?? string.Empty, fuenteNormal, colorTexto, rectTransaccion, columnas[5].Alineacion);
        }

        private static void AgregarPaginacionYFooter(PdfDocument document, EstilosPdf estilos)
        {
            int totalPaginas = document.PageCount;
            XFont fuentePaginacion = estilos.Fuente(EnumReportesTipoLetra.Paginacion);
            XFont fuenteFooter = estilos.Fuente(EnumReportesTipoLetra.Normal);

            XBrush colorPaginacion = estilos.Pincel(EnumReportesColores.TextoPaginacion);

            XBrush colorInvertido = estilos.Pincel(EnumReportesColores.TextoInvertido);
            XBrush fondoFooter = estilos.Pincel(EnumReportesColores.FondoFooter);

            for (int i = 0; i < totalPaginas; i++)
            {
                PdfPage paginaActual = document.Pages[i];
                using XGraphics gfxPagina = XGraphics.FromPdfPage(paginaActual);

                string textoPaginacion = $"Página {i + 1}/{totalPaginas}";
                XSize tamanoTexto = gfxPagina.MeasureString(textoPaginacion, fuentePaginacion);

                double posicionX = estilos.AnchoPagina - EstilosPdf.MargenDerecho - tamanoTexto.Width;
                gfxPagina.DrawString(textoPaginacion, fuentePaginacion, colorPaginacion, posicionX, 30);

                double altoFooter = 54;
                double inicioFooterY = estilos.AltoPagina - altoFooter;

                XRect rectFooter = new(0, inicioFooterY, estilos.AnchoPagina, altoFooter);
                gfxPagina.DrawRectangle(fondoFooter, rectFooter);

                string texto1 = "Si tienes dudas sobre tus movimientos en Inter Pay comunícate a través de nuestros canales: Línea de Atención al";
                string texto2 = "Cliente: 323 255 4455. Línea Nacional 01 8000 942 777. Línea Bogotá 560 5000";


                double anchoRealTexto = gfxPagina.MeasureString(texto1, fuenteFooter).Width;
                double inicioXCentrado = (estilos.AnchoPagina - anchoRealTexto) / 2;
                double linea1Y = inicioFooterY + 16;
                double linea2Y = linea1Y + 14;

                XRect cajaTextoLinea1 = new(inicioXCentrado, linea1Y, anchoRealTexto, 14);
                XRect cajaTextoLinea2 = new(inicioXCentrado, linea2Y, anchoRealTexto, 14);

                gfxPagina.DrawString(texto1, fuenteFooter, colorInvertido, cajaTextoLinea1, XStringFormats.TopLeft);
                gfxPagina.DrawString(texto2, fuenteFooter, colorInvertido, cajaTextoLinea2, XStringFormats.TopLeft);
            }
        }

        private static void ConfigurarSeguridadPdf(PdfDocument document, ClientePrp dataCliente)
        {
            string documentoIdentidad = dataCliente.CppNumeroDocumento ?? string.Empty;

            if (!string.IsNullOrEmpty(documentoIdentidad))
            {
                string password = documentoIdentidad.Length >= 4
                    ? documentoIdentidad[^4..]
                    : documentoIdentidad;

                document.SecuritySettings.UserPassword = password;
                document.SecuritySettings.OwnerPassword = password;
            }
        }

        private static NumberFormatInfo ObtenerFormatoPesos()
        {
            NumberFormatInfo formato = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            formato.CurrencySymbol = "$ ";
            formato.CurrencyGroupSeparator = ".";
            formato.CurrencyDecimalSeparator = ",";
            formato.CurrencyNegativePattern = 1;

            return formato;
        }

        private static List<string> DividirTextoEnLineas(string texto, int caracteresPorLinea, int maxLineas = 2)
        {
            List<string> lineas = [];
            if (string.IsNullOrEmpty(texto)) return lineas;

            string[] palabras = texto.Split(' ');
            string lineaActual = string.Empty;

            foreach (string palabra in palabras)
            {
                if (lineas.Count == maxLineas) break;

                if ((lineaActual + palabra).Length > caracteresPorLinea)
                {
                    if (!string.IsNullOrEmpty(lineaActual))
                    {
                        lineas.Add(lineaActual.TrimEnd());
                        lineaActual = string.Empty;

                        if (lineas.Count == maxLineas) break;
                    }

                    if (palabra.Length > caracteresPorLinea)
                    {
                        lineas.Add(palabra[..caracteresPorLinea]);
                        lineaActual = palabra[caracteresPorLinea..] + " ";
                        continue;
                    }
                }
                lineaActual += palabra + " ";
            }

            if (!string.IsNullOrEmpty(lineaActual) && lineas.Count < maxLineas)
            {
                lineas.Add(lineaActual.TrimEnd());
            }

            return lineas;
        }
        #endregion
    }
}
