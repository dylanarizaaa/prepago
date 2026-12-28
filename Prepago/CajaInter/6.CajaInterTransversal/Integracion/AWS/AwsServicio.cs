using _6.CajaInterTransversal.Entidades.Configuracion;
using _6.CajaInterTransversal.Interface;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;

namespace _6.CajaInterTransversal.Integracion.AWS
{
    public class AwsServicio : IAwsServicio
    {
        private readonly AmazonS3Client _amazonS3;
        private readonly string _bucketName;

        public AwsServicio(IOptions<AlmacenamientoArchivosSettings> opcionesArchivos, IConfiguration configuration)
        {
            _bucketName = opcionesArchivos.Value.BucketName;
            string? regionConfig = configuration?.GetValue<string>("AWS:Region");
            RegionEndpoint region = RegionEndpoint.GetBySystemName(regionConfig);
            AmazonS3Config config = new() { RegionEndpoint = region };

#if DEBUG
            AwsSettings awsConfig = new()
            {
                AccessKey = "",
                SecretKey = "",
                SessionToken = ""
            };

            SessionAWSCredentials credentials = new(awsConfig.AccessKey, awsConfig.SecretKey, awsConfig.SessionToken);
            _amazonS3 = new AmazonS3Client(credentials, config);
#else
            _amazonS3 = new AmazonS3Client(config);
#endif
        }

        public async Task<bool> SubirArchivo(string nombreClave, Stream archivo, string tipoContenido, string? nombreBucket = null)
        {
            try
            {
                string bucket = string.IsNullOrWhiteSpace(nombreBucket)
                    ? _bucketName
                    : nombreBucket;

                PutObjectRequest peticion = new()
                {
                    BucketName = bucket,
                    Key = nombreClave,
                    InputStream = archivo,
                    ContentType = tipoContenido
                };

                PutObjectResponse respuesta = await _amazonS3.PutObjectAsync(peticion);

                if (respuesta.HttpStatusCode != System.Net.HttpStatusCode.OK)
                {
                    throw new Exception("Error cargando el archivo a S3.");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar archivo en S3: {ex.Message}");
                throw new Exception("Se produjo un error al subir el archivo.", ex);
            }
        }
    }
}