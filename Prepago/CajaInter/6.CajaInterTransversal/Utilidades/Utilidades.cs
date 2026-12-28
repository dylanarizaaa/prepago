using _6.CajaInterTransversal.Interface;
using ClosedXML.Excel;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.RegularExpressions;

namespace _6.CajaInterTransversal.Utilidades
{
    public class Utilidades(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : IUtilidades
    {
        public DateTime ObtenerFechaColombia()
        {
            IConfigurationSection horasRestantes = configuration.GetRequiredSection("HorasRestantes");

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
        /// Método que permite obtener el usuario enviado por el encabezado
        /// </summary>
        /// <returns>Usuario</returns>
        public string ObtenerUsuario()
        {
            try
            {
                IHeaderDictionary headers = httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("Usuario", out StringValues Usuario);
                return Usuario.ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }

        }


        public byte[] DescargarExcelCifrado(DataTable datos, string passwordCifrado, string nombreArchivo)
        {
            try
            {
                // 1. Crear archivo Excel en memoria usando ClosedXML
                byte[] archivoExcel;
                using (var msExcel = new MemoryStream())
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Datos");
                        ws.Cell(1, 1).InsertTable(datos, "MiTabla", true);
                        wb.SaveAs(msExcel);
                    }
                    archivoExcel = msExcel.ToArray();
                }

                // 2. Crear archivo ZIP con contraseña usando SharpZipLib
                using (var zipStream = new MemoryStream())
                using (var zipOutput = new ZipOutputStream(zipStream))
                {
                    zipOutput.SetLevel(9); // Máxima compresión
                    zipOutput.Password = passwordCifrado;

                    // Crear entrada ZIP
                    var entry = new ZipEntry(string.Concat(nombreArchivo,".xls"))
                    {
                        DateTime = DateTime.Now
                    };

                    zipOutput.PutNextEntry(entry);
                    zipOutput.Write(archivoExcel, 0, archivoExcel.Length);
                    zipOutput.Finish();

                    return zipStream.ToArray();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⛔ INNER EXCEPTION DescargarExcelCifrado:");
                Console.WriteLine(ex);
                Console.WriteLine("⛏ STACK TRACE DescargarExcelCifrado:");
                Console.WriteLine(ex.InnerException?.StackTrace);
            }
            return new byte[0]; // Corrección: Se inicializa correctamente la matriz vacía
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
    }
}
