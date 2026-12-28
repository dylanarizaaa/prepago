using _2.SaldosContratosDatos.ModelosPrepago;
using _6.SaldosTransversal.Entidades;

namespace _4.SaldosDatos.Interface
{
    public interface IRepositorio
    {
        /// <summary>
        /// Método que permite consultar el saldo de una cuenta
        /// </summary>
        /// <param name="NumeroDocumento">Número de identificación</param>
        /// <param name="IdTipoDocumento">Tipo identificación</param>
        /// <param name="TipoPrepago">Tipo cuenta prepago</param>
        /// <returns>Saldo de la cuenta</returns>
        public decimal ConsultarSaldo(string? NumeroDocumento, string? IdTipoDocumento, short? TipoPrepago);

        public Task<ResultadoPaginado<DetalleMovimientosPorCuentum>> ConsultarMovimientos(RequestConsultarMovimientos request, List<int> IdTiposMovimiento, List<short> idEstadosMovimiento);

        /// <summary>
        /// Método que consulta si un cliente tiene cuenta prepago
        /// </summary>
        /// <param name="NumeroDocumento"></param>
        /// <param name="IdTipoDocumento"></param>
        /// <param name="TipoPrepago"></param>
        /// <returns></returns>
        public PrepagoClientePrp? ConsultarCuentaPrepago(string NumeroDocumento, string IdTipoDocumento, short TipoPrepago, short Estadoprepago);

        /// <summary>
        /// Método que consulta el listado de precios a recargar
        /// </summary>
        /// <returns></returns>
        public List<decimal> ConsultaPreciosRecargaQr();

        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>Lista de objetos con el identificador de la solicitud y el valor de la transferencia.</returns>
        public List<ResponseValorTransferencia> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes);

        public Task<ResponseNumeroBolsillo?> ConsultarNumeroBolsillo(string IdTipoDocumento, string NumeroDocumento, short IdTipoPrepago);

        public ClientePrp? ConsultarCliente(string? TipoDocumento, string? NumeroDocumento);
    }
}
