using RestSharp;

namespace _6.TransaccionesTransversal.Interface
{
    public interface IIntegraciones
    {
        /// <summary>
        /// Obtiene el valor de un parámetro desde el framework de configuración interno.
        /// </summary>
        /// <param name="llave">Clave del parámetro a consultar.</param>
        /// <returns>Valor del parámetro como string.</returns>
        public Task<string> ObtenerParametroFramework(string llave);

        /// <summary>
        /// Obtiene el valor de un parámetro desde AWS Parameter Store.
        /// </summary>
        /// <param name="llave">Clave del parámetro a consultar.</param>
        /// <returns>Valor del parámetro como string.</returns>
        public Task<string> ObtenerParametroParameterStoreAWS(string llave);

        /// <summary>
        /// Realiza una petición HTTP genérica a una API y deserializa la respuesta al tipo especificado.
        /// </summary>
        /// <typeparam name="T">Tipo de objeto esperado en la respuesta.</typeparam>
        /// <param name="httpMethod">Método HTTP a utilizar (GET, POST, etc.).</param>
        /// <param name="url">URL de la API de destino.</param>
        /// <param name="headers">Encabezados opcionales de la petición.</param>
        /// <param name="parameters">Parámetros opcionales de la petición.</param>
        /// <param name="content">Contenido opcional del cuerpo de la petición.</param>
        /// <returns>Objeto deserializado de tipo T o null si falla.</returns>
        public Task<T?> SendRequestAsync<T>(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);

        /// <summary>
        /// Realiza una petición HTTP genérica a una API y retorna la respuesta completa de RestSharp.
        /// </summary>
        /// <param name="httpMethod">Método HTTP a utilizar (GET, POST, etc.).</param>
        /// <param name="url">URL de la API de destino.</param>
        /// <param name="headers">Encabezados opcionales de la petición.</param>
        /// <param name="parameters">Parámetros opcionales de la petición.</param>
        /// <param name="content">Contenido opcional del cuerpo de la petición.</param>
        /// <returns>Respuesta de RestSharp o null si falla.</returns>
        public Task<RestResponse?> SendRequestAsync(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);

        /// <summary>
        /// Realiza una petición HTTP genérica a una API de forma sincrónica y retorna la respuesta completa de RestSharp.
        /// </summary>
        /// <param name="httpMethod">Método HTTP a utilizar (GET, POST, etc.).</param>
        /// <param name="url">URL de la API de destino.</param>
        /// <param name="headers">Encabezados opcionales de la petición.</param>
        /// <param name="parameters">Parámetros opcionales de la petición.</param>
        /// <param name="content">Contenido opcional del cuerpo de la petición.</param>
        /// <returns>Respuesta de RestSharp o null si falla.</returns>
        public RestResponse? SendRequest(HttpMethod httpMethod, string url, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null, object? content = null);
    }
}
