using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using _4.SeguridadTransversal.Entidades.Interface;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace _2.SeguridadNegocio
{
    public class Negocio(IHttpContextAccessor _httpContextAccessor, IIntegraciones _integraciones) : INegocio
    {
        /// <summary>
        /// Generar Token
        /// </summary>
        /// <param name="SolicitudToken"></param>
        /// <returns></returns>
        public Task<InitiateAuthResponse> ObtenerToken(TokenSolicitud SolicitudToken)
        {
            try
            {
                return _integraciones.ObtenerToken(SolicitudToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************Error de ECS (Negocio)***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                throw new Exception("Error obteniedo Token (negocio)", ex);
            }
        }

        /// <summary>
        /// Método que permite realizar la validación de un código otp y generación de movimiento de pago prepago
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar el pago con cuenta prepago</param>
        /// <returns>Objeto con la información de la acción</returns>
        public async Task<RespuestaGeneral<ResponsePagarPrepago>?> PagarPrepago(RequestPagarPrepago DatosMovimiento)
        {
            IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
            headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
            headers.TryGetValue("Usuario", out StringValues Usuario);
            string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.PagarPrepago, EnumBaseUrlApi.UrlApiPrepago);

            return await _integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await _integraciones.SendRequestAsync<RespuestaGeneral<ResponsePagarPrepago>>(
                    HttpMethod.Post,
                    ApiUrl,
                    headers: new Dictionary<string, string>
                    {
                        { "IdAplicacion", IdAplicacion.ToString() },
                        { "Usuario", Usuario.ToString() },
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: DatosMovimiento);
            });
        }


        /// <summary>
        /// Notificacion del estado de la transaccion por novasoft
        /// </summary>
        /// <param name="Notificacion"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>?>?> NotificacionTransaccionNovasoft(List<RequestNotificacionTransaccion> Notificacion)
        {
            IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
            headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
            headers.TryGetValue("Usuario", out StringValues Usuario);
            string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.EstadoLoteSolicitudRetiro, EnumBaseUrlApi.UrlApiPrepago);

            return await _integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await _integraciones.SendRequestAsync<RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>?>>(
                    HttpMethod.Post,
                    ApiUrl,
                    headers: new Dictionary<string, string>
                    {
                        { "IdAplicacion", IdAplicacion.ToString()},
                        { "Usuario", Usuario.ToString() },
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: Notificacion);
            });
        }

        /// <summary>
        /// Método que permite generar un código OTP
        /// </summary>
        /// <param name="DatosEnvio"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseEnvioMensajeTransaccional>?> EnviarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio)
        {
            IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
            headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
            headers.TryGetValue("Usuario", out StringValues Usuario);
            string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.EnviarMensajeOTP, EnumBaseUrlApi.UrlApiPrepago);

            return await _integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseEnvioMensajeTransaccional>>(
                    HttpMethod.Post,
                    ApiUrl,
                    headers: new Dictionary<string, string>
                    {
                        { "IdAplicacion", IdAplicacion.ToString()},
                        { "Usuario", Usuario.ToString() },
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: DatosEnvio);
            });
        }

        /// <summary>
        /// Método que permite consultar si un documento tiene cuenta prepago
        /// </summary>
        /// <param name="TipoDocumento">Tipo documento</param>
        /// <param name="NumeroDocumento">Numero de documento</param>
        /// <param name="TipoPrepago">Tipo de cuenta</param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseCuentaPrepago>?> ConsultarCuentaPrepago(EnumTipoDocumento TipoDocumento, string? NumeroDocumento, EnumTipoPrepago TipoPrepago)
        {
            try
            {
                string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.ConsultarCuentaPrepago, EnumBaseUrlApi.UrlApiPrepago);

                return await _integraciones.SolicitarTokenKeycloak(async (token) =>
                {
                    return await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseCuentaPrepago>?>(
                        HttpMethod.Get,
                        ApiUrl,
                        headers: new Dictionary<string, string>
                        {
                            { "Authorization", $"Bearer {token}" }
                        },
                        parameters: new Dictionary<string, string>
                        {
                            { "TipoDocumento", ((short)TipoDocumento).ToString()},
                            { "NumeroDocumento", NumeroDocumento ?? string.Empty },
                            { "TipoPrepago", ((short)TipoPrepago).ToString() }
                        }
                    );
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************Error de ECS (Negocio)***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                throw new Exception("Error Consultando Cuenta Prepago (negocio)", ex);
            }
        }

        /// <summary>
        /// Método que permite realizar la validación de un código otp y generación de movimiento de pago prepago
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar el pago con cuenta prepago</param>
        /// <returns>Objeto con la información de la acción</returns>
        public async Task<RespuestaGeneral<ResponseAnulacion>?> GenerarAnulacionGuia(RequestAnulacion DatosMovimiento)
        {
            try
            {
                IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
                headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
                headers.TryGetValue("Usuario", out StringValues Usuario);
                string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.AnulacionGuia, EnumBaseUrlApi.UrlApiPrepago);

                return await _integraciones.SolicitarTokenKeycloak(async (token) =>
                {
                    return await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseAnulacion>?>(
                        HttpMethod.Post,
                        ApiUrl,
                        headers: new Dictionary<string, string>
                        {
                            { "IdAplicacion", IdAplicacion.ToString()},
                            { "Usuario", Usuario.ToString() },
                            { "Authorization", $"Bearer {token}" }
                        },
                        content: DatosMovimiento);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************Error de GenerarAnulacionGuia ECS (Negocio)***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                throw new Exception("Error GenerarAnulacionGuia (negocio)", ex);
            }
        }


        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="Datos"></param>
        /// <returns></returns>
        public async Task MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(RequestMarcarRegistroCajaBanco Datos)
        {
            IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
            headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
            headers.TryGetValue("Usuario", out StringValues Usuario);
            string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.MarcarRegistroCajaBancoAuxiliar, EnumBaseUrlApi.UrlApiPrepago);

            await _integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await _integraciones.SendRequestAsync<object>(
                    HttpMethod.Post,
                    ApiUrl,
                    headers: new Dictionary<string, string>
                    {
                        { "IdAplicacion", IdAplicacion.ToString()},
                        { "Usuario", Usuario.ToString() },
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: Datos);
            });
        }

        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>
        /// Un objeto que contiene la lista de valores de transferencia encontrados.
        /// Si no se encuentran datos, la respuesta tendrá la propiedad <c>Error</c> en <c>true</c> y un mensaje descriptivo.
        /// </returns>
        public async Task<RespuestaGeneral<List<ResponseValorTransferencia>?>?> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes)
        {
            IHeaderDictionary headers = _httpContextAccessor.HttpContext.Request.Headers;
            headers.TryGetValue("IdAplicacion", out StringValues IdAplicacion);
            headers.TryGetValue("Usuario", out StringValues Usuario);
            string ApiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.ConsultarPreciosSolcitudTransferencia, EnumBaseUrlApi.UrlApiPrepago);

            return await _integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await _integraciones.SendRequestAsync<RespuestaGeneral<List<ResponseValorTransferencia>?>?>(
                    HttpMethod.Post,
                    ApiUrl,
                    headers: new Dictionary<string, string>
                    {
                        { "IdAplicacion", IdAplicacion.ToString()},
                        { "Usuario", Usuario.ToString() },
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: ListaSolicitudes);
            });
        }
    }
}