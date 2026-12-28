using _6.CajaInterTransversal.Cache;
using _6.CajaInterTransversal.Enumerables;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _6.CajaInterTransversal.Integracion
{
    public interface IAwsParameterStoreService
    {
        Task<string> GetParameterCacheAsync(string parameterName);
        Task<string> GetParameterAsync(string parameterName);
        Task PutParameterAsync(string parameterName, string value);
        Task<Dictionary<string, string>> GetParametersByPathCache(string path);
        Task<Dictionary<string, string>> GetParametersByPath(string path);
    }

    // Implementación del servicio
    public class AwsParameterStoreService(IAmazonSimpleSystemsManagement _ssmClient, ILogger<AwsParameterStoreService> _logger, ICajaInterCache _descuentosCache, IConfiguration _configuration) : IAwsParameterStoreService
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
        public async Task<string> GetParameterAsync(string parameterName)
        {
            GetParameterRequest request = new()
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

        public async Task<Dictionary<string, string>> GetParametersByPathCache(string path)
        {
            double hoursInCache = double.Parse(_configuration["ServiciosExternos:HorasProcesamiento"]!);

            string cacheKey = _descuentosCache.CreateKey(EnumLlavesCache.ParametrosAwsKms, path);

            async Task<Dictionary<string, string>> getParameters()
            {
                return await GetParametersByPath(path);
            }

            Dictionary<string, string>? resultadoCache = await _descuentosCache.GetOrCreateCachedValueAsync(
                key: cacheKey,
                callback: getParameters!,
                duration: TimeSpan.FromHours(hoursInCache)
            );

            if (resultadoCache != null)
            {
                return resultadoCache;
            }

            return [];
        }

        public async Task<Dictionary<string, string>> GetParametersByPath(string path)
        {
            Dictionary<string, string> parametrosDiccionario = [];

            GetParametersByPathRequest request = new()
            {
                Path = path,
                Recursive = true,
                WithDecryption = true
            };

            try
            {
                GetParametersByPathResponse response = await _ssmClient.GetParametersByPathAsync(request);

                foreach (Parameter parameter in response.Parameters)
                {
                    parametrosDiccionario.Add(parameter.Name, parameter.Value);
                }

                while (!string.IsNullOrEmpty(response.NextToken))
                {
                    request.NextToken = response.NextToken;
                    response = await _ssmClient.GetParametersByPathAsync(request);

                    foreach (Parameter parameter in response.Parameters)
                    {
                        parametrosDiccionario.Add(parameter.Name, parameter.Value);
                    }
                }

                return parametrosDiccionario;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al acceder a Parameter Store para la ruta {Path}.", path);
                throw;
            }
        }
    }
}
