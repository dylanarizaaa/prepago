using _2.DescuentoContratoDatos.ModelosPrepago;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;

namespace _4.DescuentoDatos.Interface
{
    public interface IRepositorio
    {

        #region DescuentoPersonalizado
        /// <summary>
        /// Metodo que agrega un descuento y registra la auditoria.
        /// </summary>
        /// <param name="descuento">Entidad DescuentoInterPayPrp</param>
        /// /// <param name="concepto">Entidad DescuentoConceptoInterpay</param>
        /// <param name="usuario">Usuario que realiza la operacion</param>
        /// <returns></returns>
        Task<bool> AgregarDescuento(DescuentoInterPayPrp descuento, List<DescuentoConceptoInterpayPrp> concepto, string usuario);
        /// <summary>
        /// Metodo que agrega un descuento y registra la auditoria.
        /// </summary>
        /// <param name="descuentosExistentes">Entidad DescuentoInterPayPrp junto con conceptos</param>
        /// <param name="Usuario">Usuario que realiza la operacion</param>
        /// <returns></returns>
        //public Task InsertarRangosDescuentos(DescuentoInterPayPrp descuento); 
        /// <summary>
        /// Metodo que elimina un descuento ya ingresado y registra la auditoria.
        /// </summary>
        Task<bool> EliminarDescuento(List<DescuentoInterPayPrp> descuentosExistentes, string usuario);

        /// <summary>
        /// Metodo que consulta el ultimo descuento insertado por identificacion y tipo de identificacion del cliente
        /// </summary>
        /// <param name="numeroDocumento">documento del cliente</param>
        /// <param name="tipoDocumento">tipo de documento del tipo EnumTipoDocumento</param>
        /// <param name="tipoPrepago">tipo de prepago por defecto PortalClientes</param>
        /// <returns></returns>
        Task<DescuentoInterPayPrp?> ConsultarUltimoDescuentoxIdentificacion(string numeroDocumento, EnumTipoDocumento tipoDocumento, EnumTipoPrepago tipoPrepago = EnumTipoPrepago.PortalClientes);
        /// <summary>
        /// Metodo que consulta la cantidad de los descuentos(Esto se utiliza para el paginado)
        /// </summary>
        /// <param name="idCliente">Id cliente</param>
        /// <returns>numero de registros</returns>
        int CantidadDescuentosxIdCliente(long idCliente);
        /// <summary>
        /// Metodo que valida si la cuenta prepago esta creada y activa.
        /// </summary>
        /// <param name="numeroDocumento">numero documento cliente</param>
        /// <param name="idTipoDocumento">Id tipo documento cliente</param>
        /// <param name="tipoPrepago">Tipo de prepago(validar tabla)</param>
        /// <param name="estadoprepago">Estado del prepago a validar</param>
        /// <returns>Retorna el cliente PrepagoClientePrp </returns>
        Task<PrepagoClientePrp?> ConsultarCuentaPrepago(string numeroDocumento, EnumTipoDocumento idTipoDocumento, short tipoPrepago, short estadoprepago);
        Task<PrepagoClientePrp?> ConsultarCuentaPrepagoXIdClientePrepago(long idCliente);
        Task ActualizarHistoricoEjecucionDescuentoAutomatico(HistorialEjecucionDescuentoAutomaticoPrp Historial);
        #endregion

        #region General
        public List<ParametrosPrepagoPrp> ConsultarParametros(List<string> Parametros);
        #endregion

        #region Auditoria
        /// <summary>
        /// Metodo que mueve una lista de descuentos existentes a la tabla de auditoria
        /// </summary>
        /// <param name="descuentosExistentes">Lista de descuentos que se van a mover a auditoria</param>
        /// <param name="usuario">Usuario que realiza la operacion</param>
        Task MoverDescuentoAuditoria(List<DescuentoInterPayPrp> descuentosExistentes, string usuario);

        /// <summary>
        /// Metodo que consulta si existe un descuento activo para un cliente
        /// </summary>
        /// <param name="idCliente">Id del cliente</param>
        /// <returns>Lista de descuentos existentes</returns>
        List<DescuentoInterPayPrp> ConsultarDescuentoExistentePorCliente(long idCliente);

        /// <summary>
        /// Metodo que mueve una lista de descuentos concepto existentes a la tabla de auditoria
        /// </summary>
        /// <param name="descuentosConceptoExistentes">Lista de descuentos concepto que se van a mover a auditoria</param>
        /// <param name="usuario">Usuario que realiza la operacion</param>
        Task MoverDescuentoConceptoAuditoria(List<DescuentoConceptoInterpayPrp> descuentosConceptoExistentes, string usuario);

        /// <summary>
        /// Metodo que consulta si existen descuentos concepto por id descuento
        /// </summary>
        /// <param name="idDescuento">Id del descuento</param>
        /// <returns>Lista de descuentos concepto existentes</returns>
        List<DescuentoConceptoInterpayPrp> ConsultarDescuentoConceptoExistentePorIdDescuento(int idDescuento);
        /// <summary>
        /// Consulta los descuentos de un cliente con paginación y retorna un objeto con el listado paginado y la información del cliente
        /// </summary>
        /// <param name="cuentaPrepago">Entidad PrepagoClientePrp que contiene la información de la cuenta prepago del cliente</param>
        /// <param name="request">Objeto RequestPaginarDescuentos con los parámetros de paginación</param>
        /// <returns>Task que retorna ResponseConsultaDescuentosPaginado con el listado de descuentos paginados y la información del cliente</returns>
        Task<ResponseConsultaDescuentosPaginado> ConsultarDescuentosIdCliente(PrepagoClientePrp cuentaPrepago, RequestPaginarDescuentos request);
        /// <summary>
        /// Consulta el detalle de conceptos de un descuento específico para un cliente. Busca tanto en tablas activas como en tablas de auditoría
        /// </summary>
        /// <param name="idCliente">Identificador del cliente</param>
        /// <param name="idDescuento">Identificador del descuento</param>
        /// <returns>Task que retorna ResponseDescuentoDetalle con la lista de conceptos asociados al descuento. Retorna null si no se encuentra el descuento o no tiene conceptos asociados</returns>
        Task<ResponseDescuentoDetalle?> ConsultarDetalleDescuento(long idCliente, int idDescuento);
        #endregion

        #region DescuentoAutomatico
        List<ConceptoDescuentoPrp> ConsultarConceptos();
        public Task InsertarReglasConHistorial(PeriodoEnviosDescuentoPrp periodo, List<HistorialEjecucionDescuentoAutomaticoPrp> historial);
        public Task CancelarReglasExistentes(List<int> idsPeriodos);
        public Task<ResultadoPaginado<ResponseReglasDescuento>> ConsultarReglasDescuento(RequestPaginarDatos request);
        public Task ModificarEstadoRegla(PeriodoEnviosDescuentoPrp? periodoEnviosDescuento);
        public Task ModificarRangosDescuentos(List<RangoEnviosDescuentoPrp> RangosDescuento);
        public List<RangoEnviosDescuentoPrp> ConsultarReglasSolapadas(RequestRangoEnvioDescuento request, List<int> estadosABuscar);
        public Task RegistrarAuditoriaUsuariosNotificaciones(AuditoriaNotificacionesUsuariosPrp auditoria);
        public Task<List<PrepagoClientePrp>> ConsultarUsuariosInterpayPaginado(int posicionInicial, int tomar, DateTime fechaReferencia);
        public Task LimpiarDescuentosExistentes(List<UsuarioConteoEnviosInterpay> ListaUsuario, HistorialEjecucionDescuentoAutomaticoPrp historialEjecucionDescuentoAutomatico);
        public Task InsertarNuevosDescuentosAsync(List<DescuentoInterPayPrp> listaDescuentosNuevos);
        public Task<HistorialEjecucionDescuentoAutomaticoPrp?> ObtenerPeriodoEjecucion(DateTime FechaEjecucion, EnumEstadoHistorialEjecucion EstadoEjecucion);
        Task<ResultadoPaginado<ResponseReglasHistorico>> ConsultarHistoricoReglas(RequestPaginarDatosHistorico request);
        public Task<List<RangoDetalle>> ConsultarReglaDetallePorIdPeriodoAsync(int idPeriodo);
        public Task<PeriodoEnviosDescuentoPrp?> ObtenerPeriodoPorId(int idPeriodo);
        public Task ActualizarHistorialPorReglaRechazada(int idPeriodo);
        public Task<PeriodoDescuento?> ConsultarPeriodoActualDescuento();
        public Task<List<RangoDescuento>> ConsultarRangosPorPeriodo(int idPeriodo);
        #endregion

        #region NotificacionUsuarios
        public Task InsertarUsuariosNotificaciones(List<NotificacionesUsuariosDescuentosPrp> usuarios);
        public Task<List<string>> ConsultarCorreosExistentes(List<string> correos);
        public Task<List<NotificacionesUsuariosDescuentosPrp>> ConsultarUsuariosANotificar(bool parametrizador);
        public Task<List<NotificacionesUsuariosDescuentosPrp>> ConsultarListaUsuariosNotificacion();
        public Task<NotificacionesUsuariosDescuentosPrp?> ConsultarUsuarioRedParametrizador(string usuarioRed);
        public Task<NotificacionesUsuariosDescuentosPrp?> ConsultarExisteCorreoParametrizador(string correo);
        public Task CrearCorreoParametrizador(NotificacionesUsuariosDescuentosPrp correo);
        public Task ActualizarUsuarioRedParametrizador(NotificacionesUsuariosDescuentosPrp usuarioRed);
        public Task<List<NotificacionesUsuariosDescuentosPrp>> ConsultarTipoUsuarioANotificar();
        public Task<int> EliminarUsuariosNotificacion(List<ushort> idsUsuariosNotificacion);
        #endregion
    }
}
