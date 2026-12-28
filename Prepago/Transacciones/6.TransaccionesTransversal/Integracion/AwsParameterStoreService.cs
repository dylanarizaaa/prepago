using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Microsoft.Extensions.Logging;

namespace _6.TransaccionesTransversal.Seguridad
{
    // Define una interfaz para facilitar la inyección de dependencias (DI)
    public interface IAwsParameterStoreService
    {
        Task<string?> GetParameterAsync(string parameterName);
    }

    // Implementación del servicio
    public class AwsParameterStoreService : IAwsParameterStoreService
    {
        private readonly IAmazonSimpleSystemsManagement _ssmClient;
        private readonly ILogger<AwsParameterStoreService> _logger;

        // El cliente IAmazonSimpleSystemsManagement se inyecta automáticamente.
        // AWS SDK lo configura usando credenciales del rol IAM del entorno (EC2, ECS, Lambda).
        public AwsParameterStoreService(
            IAmazonSimpleSystemsManagement ssmClient,
            ILogger<AwsParameterStoreService> logger)
        {
            _ssmClient = ssmClient;
            _logger = logger;
        }

        /// <summary>
        /// Consulta un parámetro específico del AWS Parameter Store.
        /// </summary>
        /// <param name="parameterName">El nombre completo del parámetro (ej: "/prod/mi-app/smtp-password").</param>
        /// <param name="decrypt">Indica si se debe descifrar el valor si es de tipo SecureString.</param>
        /// <returns>El valor del parámetro, o null si no se encuentra.</returns>
        public async Task<string> GetParameterAsync(string parameterName)
        {
            GetParameterRequest request = new ()
            {
                Name = parameterName,
                WithDecryption = false
            };

            try
            {
                GetParameterResponse response = await _ssmClient.GetParameterAsync(request);

                if (response.Parameter != null)
                {
                    return response.Parameter.Value;
                }

                _logger.LogWarning("Parámetro no encontrado: {ParameterName}", parameterName);
                return string.Empty;
            }
            catch (ParameterNotFoundException)
            {
                _logger.LogError("El parámetro {ParameterName} no existe en Parameter Store.", parameterName);
                return string.Empty;
            }
            catch (AmazonSimpleSystemsManagementException ex)
            {
                // Manejo de errores de AWS (ej: problemas de permisos IAM)
                _logger.LogError(ex, "Error al acceder a Parameter Store para {ParameterName}.", parameterName);
                // Dependiendo de tu política de seguridad, podrías lanzar una excepción o devolver null
                throw;
            }
        }
    }
}
