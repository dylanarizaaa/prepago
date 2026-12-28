using _6.CajaInterTransversal.Entidades.Configuracion;
using _6.CajaInterTransversal.Interface;
using Microsoft.Extensions.Options;

namespace _6.CajaInterTransversal.Integracion.Excel
{
    /// <summary>
    /// Servicio responsable únicamente de subir archivos Excel a S3.
    /// No genera Excel ni produce URLs: esas responsabilidades son independientes.
    /// </summary>
    public class ServicioExcel(IAwsServicio awsServicio, IOptions<AlmacenamientoArchivosSettings> settings) : IServicioExcel
    {
        private readonly AlmacenamientoArchivosSettings _settings = settings.Value;

        /// <summary>
        /// Sube el contenido binario de un archivo Excel a S3 y retorna la clave (path) del objeto en el bucket.
        /// El llamador es responsable de generar la URL prefirmada usando esa clave.
        /// </summary>
        public async Task<string> SubirArchivoExcelAsync(byte[] contenido, string prefijoNombreArchivo)
        {
            if (contenido == null || contenido.Length == 0)
            {
                throw new InvalidOperationException("No hay datos para publicar el archivo Excel.");
            }

            string nombreArchivo = $"{prefijoNombreArchivo}{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            string claveS3 = $"{_settings.PrefijoS3.TrimEnd('/')}/{nombreArchivo}";
            const string tipoContenido = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            using MemoryStream stream = new(contenido);
            bool exito = await awsServicio.SubirArchivo(claveS3, stream, tipoContenido, null);

            if (!exito)
            {
                throw new InvalidOperationException($"No fue posible subir el archivo '{nombreArchivo}' a S3.");
            }

            return claveS3;
        }
    }
}
