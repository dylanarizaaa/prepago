using _6.SaldosTransversal.Entidades;

namespace _3.SaldosNegocio.Interface
{
    public interface INegocio
    {
        public RespuestaGeneral<decimal> ConsultarSaldo(RequestDatosUsuario Datos);
        public Task<RespuestaGeneral<ResponseConsultarMovimientos>> ConsultarMovimientos(RequestConsultarMovimientos DataMovimientos);
        public RespuestaGeneral<ResponseCuentaPrepago> ConsultarCuentaPrepago(RequestDatosUsuario Datos);
        public RespuestaGeneral<List<decimal>> ConsultaPreciosRecargaQr();

        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>
        /// Un objeto que contiene la lista de valores de transferencia encontrados.
        /// Si no se encuentran datos, la respuesta tendrá la propiedad <c>Error</c> en <c>true</c> y un mensaje descriptivo.
        /// </returns>
        public RespuestaGeneral<List<ResponseValorTransferencia>> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes);

        public Task<RespuestaGeneral<ResponseNumeroBolsillo>> ConsultarBolsilloUsuario(RequestDatosUsuario request);
    }
}
