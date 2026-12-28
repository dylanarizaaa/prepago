using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;

namespace _3.DescuentoNegocio.Interface
{
    public interface INegocio
    {
        #region DescuentoPersonalizado
        /// <summary>
        /// Metodo que agrega un descuento y registra la auditoria.
        /// </summary>
        /// <param name="descuento"></param>
        /// <returns>RespuestaGeneral</returns>
        Task<RespuestaGeneral<bool>> AgregarDescuento(RequestDescuento descuento);

        /// <summary>
        /// Metodo que hace un borrado logico del sistema , inactiva el descuento activo 
        /// </summary>
        /// <param name="idCliente"></param>
        Task<RespuestaGeneral<bool>> EliminarDescuento(long idCliente);
        /// <summary>
        /// Metodo para obtener el ultimo descuento por identificacion y tipo de identificacion del cliente
        /// </summary>
        /// <param name="numeroDocumento"></param>
        /// <param name="tipoDocumento">tipo de documento del tipo EnumTipoDocumento</param>
        /// <param name="tipoPrepago">tipo de prepago por defecto PortalClientes</param>
        /// <returns></returns>
        Task<RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>> ConsultarUltimoDescuentoxIdentificacion(string numeroDocumento, EnumTipoDocumento tipoDocumento, EnumTipoPrepago tipoPrepago = EnumTipoPrepago.PortalClientes);
        /// <summary>
        /// Metodo para listar clientes por Tipo y numero de identificacion
        /// </summary>
        /// <param name="request">RequestPaginarDescuentos</param>
        /// <returns>Si no existe en la Base de prepagos retorna null , si esta pero no tiene descuentos retorna IEnumerable<ResponseDescuento> en 0
        /// y por ultimo si tiene descuentos devuelve una lista de IEnumerable<ResponseDescuento>
        /// </returns>
        Task<RespuestaGeneral<ResponseConsultaDescuentosPaginado>> ListarDescuentosCliente(RequestPaginarDescuentos request);

        /// <summary>
        /// Consulta el detalle de conceptos de un descuento por idCliente e idDescuento.
        /// Consulta tanto en tablas activas como en tablas de auditoría y retorna los conceptos con su información completa.
        /// </summary>
        /// <param name="idCliente">Id del cliente</param>
        /// <param name="idDescuento">Id del descuento</param>
        /// <returns>RespuestaGeneral con ResponseDescuentoDetalle que contiene la lista de conceptos y sus detalles</returns>
        Task<RespuestaGeneral<ResponseDescuentoDetalle>> ConsultaDetalleDescuento(long idCliente, int idDescuento);

        #endregion

        #region DescuentoAutomatico
        public Task<RespuestaGeneral<bool>> InsertarPeriodoDescuento(RequestRangoEnvioDescuento request);
        public Task<RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>> ConsultarReglasDescuento(RequestPaginarDatos request);
        public Task<RespuestaGeneral<bool>> ModificarEstadoRegla(RequestDecisionRegla request);
        Task<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> ConsultarHistoricoReglas(RequestPaginarDatosHistorico request);
        public Task<RespuestaGeneral<List<RangoDetalle>>> ConsultarRangosDescuentoPeriodo(int idPeriodo);
        public RespuestaGeneral<List<ResponseConceptos>> ObtenerListaDeConceptos();
        #endregion

        #region NotificacionUsuarios
        public Task<RespuestaGeneral<bool>> VerificarCorreoUsuario();
        public Task<RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>> ConsultarUsuariosNotificacion();
        public Task<RespuestaGeneral<bool>> CrearUsuariosNotificacion(RequestNotificacionesUsuariosDescuentos request);
        public Task<RespuestaGeneral<bool>> EliminarUsuariosNotificacion(RequestEliminarUsuarioNotificacion request);
        #endregion

    }
}
