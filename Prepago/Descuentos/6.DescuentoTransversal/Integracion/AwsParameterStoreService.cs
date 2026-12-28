using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Interface;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6.DescuentoTransversal.Integracion
{
    public class AwsParameterStoreService(IAmazonSimpleSystemsManagement _ssmClient, ILogger<AwsParameterStoreService> _logger, IDescuentosCache _descuentosCache, IConfiguration _configuration) : IAwsParameterStoreService
    {
        /// <summary>
        /// Consulta un parámetro específico desde cache.
        /// </summary>
        /// <param name="parameterName">llave del parametro</param>
        /// <param name="hoursInCache">Indica el tiempo que se almacena en cache el parametro</param>
        /// <returns>El valor del parámetro, o null si no se encuentra.</returns>
        public async Task<string> GetParameterCacheAsync(string parameterName)
        {
            double hoursInCache = double.Parse(_configuration["ServiciosExternos:HorasProcesamiento"]!);

            async Task<string> getParameter()
            {
                return await GetParameterAsync(parameterName);
            }

            return await _descuentosCache.GetOrCreateCachedValueAsync(
                key: parameterName,
                callback: getParameter!,
                duration: TimeSpan.FromHours(hoursInCache)
            ) ?? "";
        }

        /// <summary>
        /// Consulta un parámetro específico del AWS Parameter Store.
        /// </summary>
        /// <param name="parameterName">El nombre completo del parámetro (ej: "/prod/mi-app/smtp-password").</param>
        /// <param name="decrypt">Indica si se debe descifrar el valor si es de tipo SecureString.</param>
        /// <returns>El valor del parámetro, o null si no se encuentra.</returns>
        public async Task<string> GetParameterAsync(string parameterName, CancellationToken cancellationToken = default)
        {
            GetParameterRequest request = new()
            {
                Name = parameterName,
                WithDecryption = true
            };

            try
            {
                GetParameterResponse response = await _ssmClient.GetParameterAsync(request, cancellationToken);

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al acceder a Parameter Store para {ParameterName}.", parameterName);
                throw;
            }
        }

        public async Task PutParameterAsync(string parameterName, string value)
        {
            try
            {
                PutParameterRequest request = new() 
                {
                    Name = parameterName,
                    Value = value,
                    Type = ParameterType.String,
                    Overwrite = true
                };

                await _ssmClient.PutParameterAsync(request);
                _logger.LogInformation("Parámetro {ParameterName} actualizado correctamente en AWS.", parameterName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al intentar actualizar el parámetro {ParameterName} en AWS.", parameterName);
                throw;
            }
        }
    }
}
