using _2.SeguridadNegocio.Interface;
using _4.SeguridadTransversal.Entidades;
using _4.SeguridadTransversal.Entidades.Entidades;
using _4.SeguridadTransversal.Entidades.Enumerables;
using _4.SeguridadTransversal.Entidades.Interface;

namespace _2.SeguridadNegocio
{
    public class NegocioDescuento(IIntegraciones _integraciones) : INegocioDescuento
    {
        public async Task<RespuestaGeneral<ResponseClienteDescuento>?> ConsultarDescuentoCliente(string numeroDocumento, EnumTipoDocumento tipoDocumento)
        {
            try
            {
                string apiUrl = _integraciones.GetApiUrl(EnumApiEndpoint.ConsultarUltimoDescuentoCliente, EnumBaseUrlApi.UrlApiPrepago);

                return await _integraciones.SolicitarTokenKeycloak(async (token) =>
                {
                    return await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseClienteDescuento>?>(
                        HttpMethod.Get,
                        apiUrl,
                        headers: new Dictionary<string, string>
                        {
                            { "Authorization", $"Bearer {token}" }
                        },
                        parameters: new Dictionary<string, string>
                        {
                            { "numeroIdentificacion", numeroDocumento },
                            { "tipoIdentificacion", ((short)tipoDocumento).ToString() }
                        });
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************Error ECS (Negocio)***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                throw new Exception("Error consultando último descuento cliente (negocio)", ex);
            }
        }

    }
}
