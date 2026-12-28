using _6.DescuentoTransversal.Interface;
using ClosedXML.Excel;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;

namespace _6.DescuentoTransversal.Utilidades
{
    public class Utilidades(IConfiguration _configuration, IHttpContextAccessor _httpContextAccessor) : IUtilidades
    {
        private readonly string KeyInt = Base64Decode(Recursos.Llaves.KeyInt);
        private const int keySize = 256;
        private const int ivSize = 128;
        private static readonly int iterations = 1000;

        /// <summary>
        /// Método que permite obtener la hora configurada para colombia.
        /// </summary>
        /// <returns>Hora actual de colombia</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public DateTime ObtenerFechaColombia()
        {
            IConfigurationSection horasRestantes = _configuration.GetRequiredSection("HorasRestantes");

            if (int.TryParse(horasRestantes?.Value, out int horas))
            {
                return DateTime.UtcNow.AddHours(horas);
            }
            else
            {
                return DateTime.UtcNow.AddHours(-5);
            }
        }


        /// <summary>
        /// Método que permite obtener el id de aplicación por el encabezado
        /// </summary>
        /// <returns>Id aplicacion</returns>
        public int ObtenerIdAplicacion()
        {
            try
            {
                IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
                return int.Parse(IdAplicacion.ToString());
            }
            catch (Exception)
            {
                return 0;
            }

        }

        /// <summary>
        /// Método que permite obtener el usuario enviado por el encabezado
        /// </summary>
        /// <returns>Usuario</returns>
        public string ObtenerUsuario()
        {
            try
            {
                IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("Usuario", out StringValues Usuario);
                return Usuario.ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public string ObtenerDescripcionEnumerable(Enum valor)
        {
            System.Reflection.FieldInfo? field = valor.GetType().GetField(valor.ToString());
            DisplayAttribute? attribute = (DisplayAttribute?)field?.GetCustomAttributes(typeof(DisplayAttribute), false).FirstOrDefault();
            return attribute?.Name ?? valor.ToString();
        }

        public string ReemplazarNumerosPorEspacio(string texto)
        {
            return Regex.Replace(texto, @"\d", "");
        }

        public byte[] GenerarExcel(DataTable datos)
        {
            byte[] archivoExcel = [0];

            try
            {
                // 1. Crear archivo Excel en memoria usando ClosedXML
                using (var msExcel = new MemoryStream())
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Datos");
                        ws.Cell(1, 1).InsertTable(datos, "MiTabla", true);
                        ws.ColumnWidth = 20;
                        wb.SaveAs(msExcel);
                    }
                    archivoExcel = msExcel.ToArray();
                }

                return archivoExcel;
            }
            catch (Exception ex)
            {
                Console.WriteLine("⛔ INNER EXCEPTION DescargarExcelCifrado:");
                Console.WriteLine(ex);
                Console.WriteLine("⛏ STACK TRACE DescargarExcelCifrado:");
                Console.WriteLine(ex.InnerException?.StackTrace);
            }
            return archivoExcel; // Corrección: Se inicializa correctamente la matriz vacía
        }

        public byte[] GenerarPDF(DataTable datos)
        {
            var documento = new PdfDocument();
            var pagina = documento.AddPage();
            var gfx = XGraphics.FromPdfPage(pagina);
            var fuente = new XFont("Verdana", 10);
            var fuenteNegrita = new XFont("Verdana", 10, XFontStyle.Bold);

            double margen = 40;
            double ejeY = margen;

            // Dimensiones de columna
            double anchoColumna = (pagina.Width - 2 * margen) / datos.Columns.Count;
            double altoColumna = 20;

            // Dibujar encabezados
            for (int i = 0; i < datos.Columns.Count; i++)
            {
                gfx.DrawRectangle(XPens.Black, margen + i * anchoColumna, ejeY, anchoColumna, altoColumna);
                gfx.DrawString(datos.Columns[i].ColumnName, fuenteNegrita, XBrushes.Black,
                    new XRect(margen + i * anchoColumna, ejeY, anchoColumna, altoColumna),
                    XStringFormats.Center);
            }

            ejeY += altoColumna;

            // Dibujar filas
            foreach (DataRow row in datos.Rows)
            {
                for (int i = 0; i < datos.Columns.Count; i++)
                {
                    gfx.DrawRectangle(XPens.Black, margen + i * anchoColumna, ejeY, anchoColumna, altoColumna);
                    gfx.DrawString(row[i]?.ToString() ?? "", fuente, XBrushes.Black,
                        new XRect(margen + i * anchoColumna + 2, ejeY + 2, anchoColumna - 4, altoColumna - 4),
                        XStringFormats.TopLeft);
                }
                ejeY += altoColumna;

                // Nueva página si se pasa del final
                if (ejeY + altoColumna > pagina.Height - margen)
                {
                    pagina = documento.AddPage();
                    gfx = XGraphics.FromPdfPage(pagina);
                    ejeY = margen;
                }
            }

            // Guardar en MemoryStream
            using var stream = new MemoryStream();
            documento.Save(stream, false);
            return stream.ToArray();
        }

        private string GenerarHtmlDesdeDataTable(DataTable datos)
        {
            var html = new System.Text.StringBuilder();
            html.Append("<html><body><table border='1'>");

            // Encabezados
            html.Append("<tr>");
            foreach (DataColumn column in datos.Columns)
            {
                html.AppendFormat("<th>{0}</th>", column.ColumnName);
            }
            html.Append("</tr>");

            // Filas
            foreach (DataRow row in datos.Rows)
            {
                html.Append("<tr>");
                foreach (var item in row.ItemArray)
                {
                    html.AppendFormat("<td>{0}</td>", item);
                }
                html.Append("</tr>");
            }

            html.Append("</table></body></html>");
            return html.ToString();
        }

        public byte[] ComprimirArchivo(byte[] archivo, string nombreArchivo, string passwordCifrado)
        {
            if (archivo == null || archivo.Length == 0)
            {
                throw new ArgumentException("El archivo no puede ser nulo o vacío.", nameof(archivo));
            }

            if (string.IsNullOrEmpty(nombreArchivo))
            {
                throw new ArgumentException("El nombre del archivo no puede ser nulo o vacío.", nameof(nombreArchivo));
            }

            if (string.IsNullOrEmpty(passwordCifrado))
            {
                throw new ArgumentException("La contraseña no puede ser nula o vacía.", nameof(passwordCifrado));
            }

            // 2. Crear archivo ZIP con contraseña usando SharpZipLib
            using (var zipStream = new MemoryStream())
            using (var zipOutput = new ZipOutputStream(zipStream))
            {
                zipOutput.SetLevel(9); // Máxima compresión
                zipOutput.Password = passwordCifrado;

                // Crear entrada ZIP
                var entry = new ZipEntry(string.Concat(nombreArchivo, ".xls"))
                {
                    DateTime = DateTime.Now
                };

                zipOutput.PutNextEntry(entry);
                zipOutput.Write(archivo, 0, archivo.Length);
                zipOutput.Finish();

                return zipStream.ToArray();
            }
        }

        private static readonly string[] MesesEnEspanol =
        {
            "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
        };

        public string ObtenerNombreMes(DateTime fecha, int mesesAdicionales = 0)
        {
            return MesesEnEspanol[fecha.AddMonths(mesesAdicionales).Month - 1];
        }

        #region Seguridad
        private readonly string PDB = Base64Decode(Recursos.Llaves.PDB);
        private readonly string EncryptionKey = Base64Decode(Recursos.Llaves.KeyEncryipt);

        /// <summary>
        /// Metodo Para Descifrar Cadenas con AES128
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public string Decrypt(string cipherText)
        {
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                byte[] bytes = Encoding.Default.GetBytes(PDB);
                Rfc2898DeriveBytes pdb = new(EncryptionKey, bytes);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using MemoryStream ms = new();
                using (CryptoStream cs = new(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
            return cipherText;
        }

        /// <summary>
        /// Codifica en Base 64
        /// </summary>
        /// <param name="base64EncodedData"></param>
        /// <returns></returns>
        private static string Base64Decode(string base64EncodedData)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }

        /// <summary>
        /// Metodo Para Descifrar Cadena Angular CryptoJs
        /// </summary>
        /// <param name="DesencriptarCuentaBancaria"></param>
        /// <returns></returns>

        public string DesencriptarCuentaBancaria(string transitmessage)
        {
            string ValorDesencriptado = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(transitmessage))
                {
                    string hexResult = Base64ToHex(transitmessage);

                    byte[] salt = HexToByteArray(hexResult[..64]);
                    byte[] iv = HexToByteArray(hexResult.Substring(64, 32));
                    byte[] encrypted = HexToByteArray(hexResult[96..]);
                    byte[] key = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(KeyInt), salt, iterations, HashAlgorithmName.SHA256).GetBytes(keySize / 8);

                    using Aes aes = Aes.Create();
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.KeySize = keySize;
                    aes.BlockSize = ivSize;
                    aes.Key = key;
                    aes.IV = iv;

                    using ICryptoTransform decryptor = aes.CreateDecryptor();

                    byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
                    ValorDesencriptado = Encoding.UTF8.GetString(decrypted);
                }
            }
            catch
            {
                ValorDesencriptado = DesencriptarCuentaBancariaSha1(transitmessage);
            }
            return ValorDesencriptado;
        }


        public string DesencriptarCuentaBancariaSha1(string transitmessage)
        {
            string ValorDesencriptado = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(transitmessage))
                {
                    string hexResult = Base64ToHex(transitmessage);

                    byte[] salt = HexToByteArray(hexResult[..64]);
                    byte[] iv = HexToByteArray(hexResult.Substring(64, 32));
                    byte[] encrypted = HexToByteArray(hexResult[96..]);
                    byte[] key = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(KeyInt), salt, iterations).GetBytes(keySize / 8);

                    using Aes aes = Aes.Create();
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.KeySize = keySize;
                    aes.BlockSize = ivSize;
                    aes.Key = key;
                    aes.IV = iv;

                    using ICryptoTransform decryptor = aes.CreateDecryptor();

                    byte[] decrypted = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
                    ValorDesencriptado = Encoding.UTF8.GetString(decrypted);
                }
            }
            catch
            {
                ValorDesencriptado = transitmessage;
            }
            return ValorDesencriptado;
        }

        private static string ByteArrayToHex(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }

        private static byte[] HexToByteArray(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] result = new byte[hex.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return result;
        }

        private static string Base64ToHex(string base64)
        {
            byte[] bytes = Convert.FromBase64String(base64);
            return ByteArrayToHex(bytes);
        }
        #endregion
    }
}
