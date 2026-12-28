using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio.Interface;
using _4.TransaccionesDatos.Datos.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using _6.TransaccionesTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System.Net;
using System.Text.Json;
using System.Transactions;

namespace _3.TransaccionesNegocio
{
    public class NegocioNovasoft(IConfiguration _configuration, IUtilidades _utilidades, IIntegraciones _integraciones, IRepositorio _repositorio, INegocio _negocio) : INegocioNovasoft
    {

        /// <summary>
        /// Método que realiza la solcitud de transferencia a novasoft
        /// </summary>
        /// <param name="DatosSolicitud"></param>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public async Task<RestResponse?> SolicitarTransferenciaNovasoft(RequestSolicitarTransaccion? DatosSolicitud, long IdSolicitudTransferencia)
        {
            RequestSolicitudTransferencia SolicitudTransferencia;
            RestResponse? RespuestNovasoft = new();
            string? Token = await LoginNovasoft(IdSolicitudTransferencia);
            if (!string.IsNullOrEmpty(Token))
            {

                SolicitudTransferencia = ArmarCuerpoRequestNovasoft(DatosSolicitud, IdSolicitudTransferencia);
                string ApiUrl = _configuration.GetRequiredSection("UrlApiNovasoft").Value + "api/prepago/SolicitarDesembolso";
                RespuestNovasoft = await _integraciones.SendRequestAsync(
                    HttpMethod.Post,
                    ApiUrl,
                    headers: new Dictionary<string, string>() { { "Authorization", $"Bearer {Token}" ?? string.Empty } },
                    content: SolicitudTransferencia);

                InsertarLogNovasoft(IdSolicitudTransferencia, RespuestNovasoft == null ? (short)HttpStatusCode.InternalServerError : (short)RespuestNovasoft.StatusCode, Newtonsoft.Json.JsonConvert.SerializeObject(SolicitudTransferencia), Newtonsoft.Json.JsonConvert.SerializeObject(RespuestNovasoft?.Content ?? RespuestNovasoft?.ErrorMessage), "SolicitarTransferenciaNovasoft");
            }
            return RespuestNovasoft;
        }

        /// <summary>
        /// Método que permite realizar la consulta del login a novasoft
        /// </summary>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public async Task<string?> LoginNovasoft(long IdSolicitudTransferencia)
        {
            ResponseLoginNovasoft? Bearer = new();
            RequestLoginNovasoft DatosLogin = new() { User = _repositorio.ConsultaParametro("UsuarioLoginNovasoft"), Password = _repositorio.ConsultaParametro("PaswordLoginNovasoft") };
            string ApiUrl = _configuration.GetRequiredSection("UrlApiNovasoft").Value + "api/Account/Login";
            RestSharp.RestResponse? RespuestaBearer = await _integraciones.SendRequestAsync(HttpMethod.Post, ApiUrl, content: DatosLogin);

            if (RespuestaBearer != null && RespuestaBearer.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Bearer = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseLoginNovasoft>(RespuestaBearer.Content ?? string.Empty);
            }

            InsertarLogNovasoft(IdSolicitudTransferencia, RespuestaBearer == null ? (short)HttpStatusCode.InternalServerError : (short)RespuestaBearer.StatusCode, JsonSerializer.Serialize(DatosLogin), JsonSerializer.Serialize(RespuestaBearer?.Content ?? RespuestaBearer?.ErrorMessage), "LoginNovasoft");
            return Bearer?.IdToken;
        }

        /// <summary>
        /// Método que permite almacenar log de los consumos a novasoft
        /// </summary>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <param name="StatusCode"></param>
        /// <param name="Request"></param>
        /// <param name="Response"></param>
        /// <param name="TipoPeticion"></param>
        public void InsertarLogNovasoft(long? IdSolicitudTransferencia, short StatusCode, string Request, string Response, string TipoPeticion)
        {
            try
            {
                LogIntegracionNovasoftPrp DatosLog = new()
                {
                    LnpIdSolicitudTransferencia = IdSolicitudTransferencia,
                    LnpStatusCode = StatusCode,
                    LnpRequest = JsonSerializer.Serialize(Request),
                    LnpResponse = Response,
                    LnpFechaTransaccion = _utilidades.ObtenerFechaColombia(),
                    LnpTipoPeticion = TipoPeticion
                };
                _repositorio.InsertarLogNovasoft(DatosLog);
            }
            catch
            {
                return;
            }
        }

        /// <summary>
        /// Método que realiza al requets para envio de solicitud de transferencia
        /// </summary>
        /// <param name="DatosSolicitud"></param>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <returns></returns>
        public RequestSolicitudTransferencia ArmarCuerpoRequestNovasoft(RequestSolicitarTransaccion? DatosSolicitud, long IdSolicitudTransferencia)
        {
            RequestSolicitudTransferencia DatosRequest = new();

            if (DatosSolicitud != null)
            {
                List<ParametrosPrepagoPrp> ListaParametros = _repositorio.ConsultarParametros();
                int EnteroFijo = Convert.ToInt16(ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "EnteroFijo")?.PprValorParametro);
                string? TextoFijo = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "TextoFijo")?.PprValorParametro;

                DatosRequest = new()
                {
                    TipoOrdenCXP = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "TipoOrdenCXP")?.PprValorParametro,
                    NumeroOrdenCXP = IdSolicitudTransferencia.ToString(),
                    NumeroIdentificacion = DatosSolicitud.NumeroDocumento,
                    FechaCausacion = _utilidades.ObtenerFechaColombia(),
                    DescripcionCausacion = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "DescripcionCausacion")?.PprValorParametro,
                    DiasPlazo = Convert.ToUInt16(ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "DiasPlazo")?.PprValorParametro),
                    IdPaisCausacion = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "IdPaisCausacion")?.PprValorParametro,
                    IdCiudadCausacion = string.IsNullOrEmpty(DatosSolicitud.IdCiudad) ? ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "CiudadPorDefecto")?.PprValorParametro : DatosSolicitud.IdCiudad,
                    RegistrosCausacion =
                [
                    new ()
                    {
                        Registro = 1,
                        DescripcionCausacion = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "DescripcionCausacion")?.PprValorParametro,
                        IdCentroCostos = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "IdCentroCostos")?.PprValorParametro,
                        NombreCentroCostos = ListaParametros?.SingleOrDefault(x => x.PprIdParametro == "NombreCentroCostos")?.PprValorParametro,
                        IdClasificador1 = TextoFijo,
                        IdClasificador2 = TextoFijo,
                        ValorDescuento = EnteroFijo,
                        BaseImpuestos = EnteroFijo,
                        PorcentajeIva = EnteroFijo,
                        ValorIva = EnteroFijo,
                        PorcentajeReteFuente = EnteroFijo,
                        ValorReteFuente = EnteroFijo,
                        PorcentajeReteIva = EnteroFijo,
                        ValorReteIva = EnteroFijo,
                        PorcentajeReteIca = EnteroFijo,
                        ValorReteIca = EnteroFijo,
                        ValorCausacion = (int)DatosSolicitud.Valor,
                        NetoCausacion = (int)DatosSolicitud.Valor
                    }
                ],
                    IdTipoIdBeneficiario = Enum.TryParse(DatosSolicitud.IdTipoDocumentoTercero, true, out EnumTipoDocumentoNovasoft tipoDocEnum)
                           ? ((int)tipoDocEnum).ToString("D2")
                           : "0",
                    NumeroIdBeneficiario = DatosSolicitud.NumeroDocumentoTercero,
                    PrimerApellidoBeneficiario = DatosSolicitud.PrimerApellidoTercero,
                    PrimerNombreBeneficiario = DatosSolicitud.PrimerNombreTercero,
                    NombresBeneficiario = DatosSolicitud.NombresTercero,
                    DireccionBeneficiario = DatosSolicitud.DireccionTercero,
                    TelefonoBeneficiario = DatosSolicitud.TelefonoTercero,
                    CorreoElectronicoBeneficiario = DatosSolicitud.CorreoTercero,
                    InformacionBancoBeneficiario = new InformacionBancoBeneficiario()
                    {
                        NumeroCuentaBancariaBen = _utilidades.DesencriptarCuentaBancaria(DatosSolicitud.NumeroCuentaTercero ?? string.Empty),
                        TipoCuentaBancoBen = Convert.ToInt16(DatosSolicitud.TipoCuentaTercero),
                        IdBancoBen = DatosSolicitud.IdBancoTercero
                    }
                };
            }
            return DatosRequest;
        }

        /// <summary>
        /// Mpetodo que recibe la respuesta sobre una solicitud de transferencia
        /// </summary>
        /// <param name="notificacion"></param>
        /// <returns></returns>
        public RespuestaGeneral<bool> NotificacionTransaccionNovasoft(RequestNotificacionTransaccion notificacion)
        {
            RespuestaGeneral<bool> response = new();
            // Validar solicitud de recogida
            SolicitudTransferenciaPrp? solicitud = _repositorio.ConsultarSolicitudRecogidaPorOrden(Convert.ToInt64(notificacion.NumeroOrdenCXP), notificacion.CodigoCPT);

            if (solicitud == null)
            {
                response.Error = true;
                response.Mensaje = "Número orden no valido";
                InsertarLogNovasoft(null, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                return response;
            }

            EnumEstadoMovimiento estadoSolicitudActual = (EnumEstadoMovimiento)solicitud.StpIdEstadoMovimiento;
            if (estadoSolicitudActual != EnumEstadoMovimiento.EnProceso)
            {
                response.Error = true;
                response.Mensaje = $"La solicitud fue ({estadoSolicitudActual}) con anterioridad.";
                InsertarLogNovasoft(solicitud.StpIdSolicitudTransferencia, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                return response;
            }

            MovimientoPrp movimiento = _repositorio.ConsultarMovimientoPorId(Convert.ToInt64(solicitud.StpIdMovimiento)) ?? new MovimientoPrp();
            try
            {
                using TransactionScope scope = new();
                if (notificacion.DatosTransaccion.Estado == EnumEstadoTransferencia.Aprobado)
                {
                    movimiento.MppNumeroAprobacion = notificacion.NumeroTransaccion;
                    solicitud.StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Aprobado;
                }
                else
                {
                    // crear movimeinto de reverso
                    Tuple<string, string, string>? cliente = _repositorio.ConsultarTipoDocumentoCliente(movimiento.MppIdPrePagoCliente);
                    if (cliente == null)
                    {
                        response.Error = true;
                        response.Mensaje = $"Error interno.";
                        InsertarLogNovasoft(solicitud.StpIdSolicitudTransferencia, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                        return response;
                    }
                    EnumTipoDocumento tipodocumento = (EnumTipoDocumento)Enum.Parse(typeof(EnumTipoDocumento), cliente.Item3);
                    RequestMovimiento DatosMovimiento = new()
                    {
                        TipoDocumento = tipodocumento,
                        NumeroDocumento = cliente.Item2,
                        TipoPrepago = EnumTipoPrepago.PortalClientes,
                        TipoMovimiento = EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria,
                        Valor = Math.Abs(movimiento.MppValor),
                        IdAplicacion = 0,
                        Usuario = "Novasoft",
                        NumeroAprobacion = notificacion.NumeroTransaccion,
                        IdMovimientoReverso = movimiento.MppIdMovimiento,
                        MotivoRechazo = notificacion.DatosTransaccion.MotivoRechazo,
                        NumeroCuenta = cliente.Item1,
                        ReportadoAcajaBanco = 1UL
                    };
                    RespuestaGeneral<long> movimientoReverso = _negocio.GenerarMovimiento(DatosMovimiento);
                    if (movimientoReverso.Error)
                    {
                        Exception ex = new(movimientoReverso.Mensaje);
                        throw ex;
                    }
                    movimiento.MppMotivoRechazo = notificacion.DatosTransaccion.MotivoRechazo;
                    solicitud.StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Rechazado;
                    movimiento.MppIdMovimientoReverso = movimientoReverso.Resultado;
                }
                solicitud.StpFechaPago = _utilidades.ObtenerFechaColombia();
                /// Actualizar los cambios del movimiento y solicitud 
                _repositorio.SaveChanges();
                scope.Complete();
                response.Resultado = true;
            }
            catch (Exception ex)
            {
                response.Mensaje = "Error Interno";
                response.Descripcion = ex.Message;
                response.Error = true;
            }

            InsertarLogNovasoft(solicitud.StpIdSolicitudTransferencia, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
            return response;
        }

        /// <summary>
        /// Mpetodo que recibe la respuesta sobre una solicitud de transferencia
        /// </summary>
        /// <param name="notificacion"></param>
        /// <returns></returns>
        public RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>> NotificacionPorLoteTransaccionNovasoft(List<RequestNotificacionTransaccion> notificacion)
        {
            try
            {
                RespuestaGeneral<List<ResponseNotificacionLoteTransaccionNovasoft>> response = new()
                {
                    Resultado = []
                };

                foreach (var item in notificacion)
                {
                    ResponseNotificacionLoteTransaccionNovasoft Result = new();
                    // Validar solicitud de recogida
                    SolicitudTransferenciaPrp? solicitud = _repositorio.ConsultarSolicitudRecogidaPorOrden(Convert.ToInt64(item.NumeroOrdenCXP), item.CodigoCPT);

                    if (solicitud == null)
                    {
                        Result.RespuestaNotificacion = false;
                        Result.Mensaje = "Número orden no valido";
                        Result.NumeroOrdenCXP = item.NumeroOrdenCXP;
                        InsertarLogNovasoft(null, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                        response.Resultado.Add(Result);
                        continue;
                    }

                    EnumEstadoMovimiento estadoSolicitudActual = (EnumEstadoMovimiento)solicitud.StpIdEstadoMovimiento;
                    if (estadoSolicitudActual != EnumEstadoMovimiento.EnProceso)
                    {
                        Result.RespuestaNotificacion = false;
                        Result.Mensaje = $"La solicitud fue ({estadoSolicitudActual}) con anterioridad.";
                        Result.NumeroOrdenCXP = item.NumeroOrdenCXP;
                        InsertarLogNovasoft(solicitud.StpIdSolicitudTransferencia, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                        response.Resultado.Add(Result);
                        continue;
                    }

                    MovimientoPrp movimiento = _repositorio.ConsultarMovimientoPorId(Convert.ToInt64(solicitud.StpIdMovimiento)) ?? new MovimientoPrp();
                    try
                    {
                        using TransactionScope scope = new();
                        if (item.DatosTransaccion.Estado == EnumEstadoTransferencia.Aprobado)
                        {
                            movimiento.MppNumeroAprobacion = item.NumeroTransaccion;
                            solicitud.StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Aprobado;
                        }
                        else
                        {
                            // crear movimeinto de reverso
                            Tuple<string, string, string>? cliente = _repositorio.ConsultarTipoDocumentoCliente(movimiento.MppIdPrePagoCliente);
                            if (cliente == null)
                            {
                                Result.RespuestaNotificacion = false;
                                Result.Mensaje = $"Error interno.";
                                Result.NumeroOrdenCXP = item.NumeroOrdenCXP;
                                InsertarLogNovasoft(solicitud.StpIdSolicitudTransferencia, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                                response.Resultado.Add(Result);
                                continue;
                            }
                            EnumTipoDocumento tipodocumento = (EnumTipoDocumento)Enum.Parse(typeof(EnumTipoDocumento), cliente.Item3);
                            RequestMovimiento DatosMovimiento = new()
                            {
                                TipoDocumento = tipodocumento,
                                NumeroDocumento = cliente.Item2,
                                TipoPrepago = EnumTipoPrepago.PortalClientes,
                                TipoMovimiento = EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria,
                                Valor = Math.Abs(movimiento.MppValor),
                                IdAplicacion = 0,
                                Usuario = "Novasoft",
                                NumeroAprobacion = item.NumeroTransaccion,
                                IdMovimientoReverso = movimiento.MppIdMovimiento,
                                MotivoRechazo = item.DatosTransaccion.MotivoRechazo,
                                NumeroCuenta = cliente.Item1,
                                ReportadoAcajaBanco = 1UL
                            };
                            RespuestaGeneral<long> movimientoReverso = _negocio.GenerarMovimiento(DatosMovimiento);

                            if (movimientoReverso.Error)
                            {
                                Result.RespuestaNotificacion = movimientoReverso.Error;
                                Result.Mensaje = movimientoReverso.Mensaje;
                                response.Resultado.Add(Result);
                                //si se produce un error , se libera el scope para que la transaccion termine y no guarde cambios
                                scope.Dispose();
                                continue;
                            }
                            movimiento.MppMotivoRechazo = item.DatosTransaccion.MotivoRechazo;
                            solicitud.StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Rechazado;
                            movimiento.MppIdMovimientoReverso = movimientoReverso.Resultado;
                        }
                        solicitud.StpFechaPago = _utilidades.ObtenerFechaColombia();
                        /// Actualizar los cambios del movimiento y solicitud 
                        _repositorio.SaveChanges();
                        scope.Complete();

                        Result = new ResponseNotificacionLoteTransaccionNovasoft()
                        {
                            RespuestaNotificacion = true,
                            NumeroTransaccion = item.NumeroTransaccion,
                            Mensaje = "Satisfactorio",
                            NumeroOrdenCXP = item.NumeroOrdenCXP
                        };

                        response.Resultado.Add(Result);
                    }
                    catch (Exception ex)
                    {
                        response.Mensaje = "Error Interno";
                        response.Descripcion = ex.Message;
                        response.Error = true;
                    }

                    InsertarLogNovasoft(solicitud.StpIdSolicitudTransferencia, 0, JsonSerializer.Serialize(notificacion), JsonSerializer.Serialize(response), "NotificacionTransaccionNovasoft");
                }

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("***************Error de ECS (Negocio)***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(ex));
                throw new Exception("Error realizando proceso de marcacion de transaccion (negocio)", ex);
                throw;
            }

        }

        /// <summary>
        /// Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="datosMovimiento">Información base del movimiento</param>
        /// <returns>Id Del movimiento</returns>
        public async Task<RespuestaGeneral<long>> SolicitarTranferencia(RequestSolicitarTransaccion? datosMovimiento)
        {
            RespuestaGeneral<long> resultado = new();

            // Validaciones iniciales
            RespuestaGeneral<long> validacion = ValidarDatosIniciales(datosMovimiento);
            if (validacion.Error)
                return validacion;

            long idCuentaPrepago = validacion.Resultado;
            BeneficiarioPrp? dataBeneficiario = ValidarBeneficiario(datosMovimiento, idCuentaPrepago);
            if (dataBeneficiario == null)
            {
                resultado.Error = true;
                resultado.Mensaje = "No se encontró información relacionada con el beneficiario";
                resultado.Resultado = 0;
                return resultado;
            }

            // Validar saldo
            if (!ValidarSaldoSuficiente(idCuentaPrepago, datosMovimiento.Valor, out string mensajeError))
            {
                resultado.Error = true;
                resultado.Mensaje = mensajeError;
                resultado.Resultado = 0;
                return resultado;
            }

            // Mapear datos del beneficiario
            MapearDatosBeneficiario(datosMovimiento, dataBeneficiario);

            // Generar movimiento
            resultado = GenerarMovimientoTransferencia(datosMovimiento);
            if (resultado.Error)
                return resultado;

            long idMovimiento = resultado.Resultado;
            long idSolicitudTransferencia = InsertarSolicitudTransferenciaDB(datosMovimiento, idCuentaPrepago, idMovimiento);

            // Procesar con Novasoft
            RestResponse? respuestaNovasoft = await SolicitarTransferenciaNovasoft(datosMovimiento, idSolicitudTransferencia);

            if (respuestaNovasoft?.StatusCode == HttpStatusCode.OK)
            {
                ProcesarRespuestaExitosaNovasoft(datosMovimiento, idCuentaPrepago, idMovimiento, idSolicitudTransferencia, respuestaNovasoft, dataBeneficiario);
            }
            else
            {
                resultado = ProcesarFalloNovasoft(datosMovimiento, idMovimiento, idSolicitudTransferencia, respuestaNovasoft);
            }

            return resultado;
        }

        /// <summary>
        /// Valida los datos iniciales de la solicitud de transferencia
        /// </summary>
        private RespuestaGeneral<long> ValidarDatosIniciales(RequestSolicitarTransaccion? datosMovimiento)
        {
            RespuestaGeneral<long> resultado = new();

            if (datosMovimiento == null)
            {
                resultado.Error = true;
                resultado.Mensaje = "No se encontró información";
                resultado.Resultado = 0;
                return resultado;
            }

            long idCuentaPrepago = _repositorio.ConsultarIdCuentaPrepago(datosMovimiento.TipoDocumento.ToString(), datosMovimiento.NumeroDocumento, (short)EnumTipoPrepago.PortalClientes);

            if (idCuentaPrepago == 0)
            {
                resultado.Error = true;
                resultado.Mensaje = "No se encontró información relacionada con el cliente";
                resultado.Resultado = 0;
                return resultado;
            }

            resultado.Error = false;
            resultado.Resultado = idCuentaPrepago;
            return resultado;
        }

        /// <summary>
        /// Valida que exista el beneficiario
        /// </summary>
        private BeneficiarioPrp? ValidarBeneficiario(RequestSolicitarTransaccion datosMovimiento, long idCuentaPrepago)
        {
            return _repositorio.ConsultarBeneficiario(datosMovimiento.TipoDocumento, datosMovimiento.NumeroDocumento, EnumTipoPrepago.PortalClientes, datosMovimiento.IdCuentabancaria);
        }

        /// <summary>
        /// Valida que el saldo sea suficiente para la transferencia
        /// </summary>
        private bool ValidarSaldoSuficiente(long idCuentaPrepago, decimal valorTransferencia, out string mensajeError)
        {
            mensajeError = string.Empty;
            decimal saldo = _repositorio.ConsultarSaldo(idCuentaPrepago);
            
            if (saldo <= 0 || saldo < valorTransferencia)
            {
                mensajeError = "Error generando transferencia: El monto a transferir excede el saldo";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Mapea los datos del beneficiario al objeto de transferencia
        /// </summary>
        private static void MapearDatosBeneficiario(RequestSolicitarTransaccion datosMovimiento, BeneficiarioPrp dataBeneficiario)
        {
            datosMovimiento.IdTipoDocumentoTercero = dataBeneficiario.TdppIdTipoDocumento;
            datosMovimiento.NumeroDocumentoTercero = dataBeneficiario.BppNumeroDocumento;
            datosMovimiento.PrimerNombreTercero = dataBeneficiario.BppPrimerNombre;
            datosMovimiento.PrimerApellidoTercero = dataBeneficiario.BppPrimerApellido;
            datosMovimiento.NombresTercero = dataBeneficiario.BppPrimerNombre + ' ' + dataBeneficiario.BppPrimerApellido;
            datosMovimiento.DireccionTercero = "No aplica";
            datosMovimiento.TelefonoTercero = "No Aplica";
            datosMovimiento.CorreoTercero = "noaplica@noaplica.com";
            datosMovimiento.NumeroCuentaTercero = dataBeneficiario.BppNumeroCuentaBancaria;
            datosMovimiento.TipoCuentaTercero = dataBeneficiario.IdTipoCuentaBancaria.ToString();
            datosMovimiento.NombreTipoCuentaTercero = dataBeneficiario.IdTipoCuentaBancariaNavigation.TcbNombreTipoCuenta;
            datosMovimiento.IdBancoTercero = dataBeneficiario.BppCodigoEntidad;
            datosMovimiento.NombreBancoTercero = dataBeneficiario.BppCodigoEntidadNavigation.EntNombreEntidad;
            datosMovimiento.ReportadoCaja = 0UL;
        }

        /// <summary>
        /// Genera el movimiento de transferencia
        /// </summary>
        private RespuestaGeneral<long> GenerarMovimientoTransferencia(RequestSolicitarTransaccion datosMovimiento)
        {
            RequestMovimiento movimiento = _negocio.MapearObjetoRequestMovimiento(datosMovimiento);
            RespuestaGeneral<long> resultado = _negocio.GenerarMovimiento(movimiento);
            
            if (resultado.Error)
            {
                Console.WriteLine($"❌ Error generando movimiento: {resultado.Mensaje}");
            }

            return resultado;
        }

        /// <summary>
        /// Procesa la respuesta exitosa de Novasoft
        /// </summary>
        private void ProcesarRespuestaExitosaNovasoft(RequestSolicitarTransaccion datosMovimiento, long idCuentaPrepago, long idMovimiento, long idSolicitudTransferencia, RestResponse respuestaNovasoft, BeneficiarioPrp dataBeneficiario)
        {
            ResponseSolicituTransferencia? respuesta = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseSolicituTransferencia>(respuestaNovasoft.Content ?? string.Empty);

            // Actualizar solicitud con código CTP
            InsertarSolicitudTransferenciaDB(datosMovimiento, idCuentaPrepago, idMovimiento, idSolicitudTransferencia, true, respuesta?.CodigoCTP ?? string.Empty);

            // Actualizar movimiento con número de aprobación
            ActualizarMovimientoConAprobacion(idMovimiento, datosMovimiento.NombreBancoTercero);

            _repositorio.ActualizarUltimaFechaTransferenciaBeneficiario(dataBeneficiario.BppIdBeneficiario);

            // Afectar caja si hay código CTP
            if (!string.IsNullOrEmpty(respuesta?.CodigoCTP))
            {
                AfectarCajaTransferencia(datosMovimiento, respuesta.CodigoCTP);
            }
        }

        /// <summary>
        /// Actualiza el movimiento con el número de aprobación de Novasoft
        /// </summary>
        private void ActualizarMovimientoConAprobacion(long idMovimiento, string? nombreBanco)
        {
            MovimientoPrp? movimientoActualizado = _repositorio.ConsultarMovimientoPorId(idMovimiento);
            if (movimientoActualizado != null)
            {
                movimientoActualizado.MppReportadoAcajaBanco = 1UL;
                movimientoActualizado.MppFranquiciaAprobacion = nombreBanco;
                _repositorio.SaveChanges();
            }
        }

        /// <summary>
        /// Afecta la caja con la transferencia exitosa
        /// </summary>
        private void AfectarCajaTransferencia(RequestSolicitarTransaccion datosMovimiento, string codigoCTP)
        {
            CAAfectacionBancoCierreDiario? datosAfectacion = new()
            {
                ValorTransaccion = datosMovimiento.Valor,
                        TipoMovimiento = EnumTipoMovimiento.TransferenciaCuentaBancaria,
                        FechaMovimiento = _utilidades.ObtenerFechaColombia(),
                NumeroAprobacion = codigoCTP,
                FranquiciaAprobacion = datosMovimiento.NombreBancoTercero ?? string.Empty
            };

            try
            {
                AfectacionCaja(datosAfectacion);
            }
            catch
            {
                _negocio.MarcarRegistroCajaBancoAuxiliar([codigoCTP], 0UL);
            }
        }

        /// <summary>
        /// Procesa el fallo de Novasoft y genera el reverso correspondiente
        /// </summary>
        private RespuestaGeneral<long> ProcesarFalloNovasoft(RequestSolicitarTransaccion datosMovimiento, long idMovimiento, long idSolicitudTransferencia, RestResponse? respuestaNovasoft)
        {
            RespuestaGeneral<long> resultado = new();

            Console.WriteLine($"❌ Novasoft falló. StatusCode: {respuestaNovasoft?.StatusCode ?? HttpStatusCode.InternalServerError} | Error: {respuestaNovasoft?.ErrorMessage ?? respuestaNovasoft?.Content ?? "Sin respuesta"}");

            // Generar reverso automático del movimiento
            RespuestaGeneral<long> resultadoReverso = GenerarReversoMovimiento(datosMovimiento, idMovimiento, "Error realizando la solicitud de transacción a Novasoft");

            if (resultadoReverso.Error)
            {
                // Si falla el reverso, registrar el error pero mantener el movimiento original
                Console.WriteLine($"⚠️ ERROR CRÍTICO: Fallo al generar reverso. ID Movimiento: {idMovimiento} | Error: {resultadoReverso.Mensaje}");
                resultado.Error = true;
                resultado.Mensaje = $"Error en Novasoft y fallo al generar reverso: {resultadoReverso.Mensaje}";
            }
            else
            {
                // Reverso exitoso
                resultado.Error = true;
                resultado.Mensaje = "Error realizando la solicitud de transacción a Novasoft. El movimiento ha sido revertido automáticamente.";
                resultado.Resultado = 0;
            }

            // Actualizar el estado de la solicitud a rechazado
            ActualizarEstadoSolicitudRechazada(idSolicitudTransferencia);

            return resultado;
        }

        /// <summary>
        /// Actualiza el estado de la solicitud de transferencia a rechazado
        /// </summary>
        private void ActualizarEstadoSolicitudRechazada(long idSolicitudTransferencia)
        {
            SolicitudTransferenciaPrp? solicitud = _repositorio.ConsultarSolicitudTransferencia(idSolicitudTransferencia);
            if (solicitud != null)
            {
                solicitud.StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.Rechazado;
                _repositorio.SaveChanges();
            }
        }

        /// <summary>
        /// Método que genera un movimiento de reverso cuando Novasoft falla después de generar el movimiento inicial
        /// </summary>
        /// <param name="datosMovimiento">Datos de la transferencia original</param>
        /// <param name="idMovimientoOriginal">ID del movimiento que se va a revertir</param>
        /// <param name="motivoRechazo">Motivo del rechazo o fallo</param>
        /// <returns>Resultado de la generación del reverso</returns>
        private RespuestaGeneral<long> GenerarReversoMovimiento(RequestSolicitarTransaccion datosMovimiento, long idMovimientoOriginal, string motivoRechazo)
        {
            RespuestaGeneral<long> respuesta = new();
            const int maxIntentos = 3;
            const int delayMilisegundos = 1000;

            try
            {
                MovimientoPrp? movimientoOriginal = _repositorio.ConsultarMovimientoPorId(idMovimientoOriginal);
                if (movimientoOriginal == null)
                {
                    Console.WriteLine($"❌ No se encontró el movimiento original {idMovimientoOriginal} para revertir");
                    respuesta.Error = true;
                    respuesta.Mensaje = "No se encontró el movimiento original para revertir";
                    return respuesta;
                }

                ClientePrp? dataCliente = _repositorio.ConsultarCliente(datosMovimiento.TipoDocumento.ToString(), datosMovimiento.NumeroDocumento);
                string nombreCompletoOrigen = string.Join(" ", new[]
                {
                    dataCliente?.CppPrimerNombre,
                    dataCliente?.CppSegundoNombre,
                    dataCliente?.CppPrimerApellido,
                    dataCliente?.CppSegundoApellido
                }.Where(n => !string.IsNullOrWhiteSpace(n)));

                PrepagoClientePrp? cuentaPrepagoOrigen = _repositorio.ConsultarClientePrepago(datosMovimiento.TipoDocumento, datosMovimiento.NumeroDocumento, datosMovimiento.TipoPrepago);
                string numeroBolsilloOrigen = cuentaPrepagoOrigen?.PpcIuc ?? string.Empty;

                RequestMovimiento datosMovimientoReverso = new()
                {
                    TipoDocumento = datosMovimiento.TipoDocumento,
                    NumeroDocumento = datosMovimiento.NumeroDocumento,
                    TipoPrepago = datosMovimiento.TipoPrepago,
                    TipoMovimiento = EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria,
                    Valor = Math.Abs(movimientoOriginal.MppValor),
                    Banco = Constantes.banco,
                    ClienteTransferencia = nombreCompletoOrigen,
                    TipoCuenta = EnumTipoCuentaBancaria.InterPay.ToString(),
                    IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                    Usuario = _utilidades.ObtenerUsuario(),
                    NumeroAprobacion = string.Empty,
                    IdMovimientoReverso = idMovimientoOriginal,
                    MotivoRechazo = motivoRechazo,
                    NumeroCuenta = numeroBolsilloOrigen,
                    ReportadoAcajaBanco = 0UL
                };

                // Intentar generar el reverso con reintentos
                for (int intento = 1; intento <= maxIntentos; intento++)
                {
                    respuesta = _negocio.GenerarMovimiento(datosMovimientoReverso);

                    if (!respuesta.Error)
                    {
                        if (movimientoOriginal != null)
                        {
                            movimientoOriginal.MppIdMovimientoReverso = respuesta.Resultado;
                            movimientoOriginal.MppMotivoRechazo = motivoRechazo;
                            _repositorio.SaveChanges();
                        }
                        
                        if (intento > 1)
                        {
                            Console.WriteLine($"✅ Reverso generado exitosamente en el intento {intento} de {maxIntentos}");
                        }
                        return respuesta;
                    }

                    if (intento < maxIntentos)
                    {
                        Console.WriteLine($"⚠️ Intento {intento} de reverso falló: {respuesta.Mensaje}. Reintentando en {delayMilisegundos}ms...");
                        Thread.Sleep(delayMilisegundos);
                    }
                }

                // Si llegamos aquí, todos los intentos fallaron
                Console.WriteLine($"❌ Todos los intentos de reverso fallaron después de {maxIntentos} intentos. Último error: {respuesta.Mensaje}");
            }
            catch (Exception ex)
            {
                respuesta.Error = true;
                respuesta.Mensaje = $"Error al generar reverso: {ex.Message}";
                Console.WriteLine($"❌ Excepción al generar reverso: {ex.Message}");
            }

            return respuesta;
        }

        /// <summary>
        /// Metodo que realiza el llamado al servicio de afectacion de caja
        /// </summary>
        /// <param name="CAAfectacionBancoCierreDiario">Informacion del movimiento</param>
        /// <returns>Información base del movimiento</returns>
        private void AfectacionCaja(CAAfectacionBancoCierreDiario datosAfectacion)
        {
            try
            {
                Console.WriteLine("***************Afectando Caja***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(datosAfectacion));

                string ApiUrl = _configuration.GetRequiredSection("UrlApiController").Value + "api/FacturacionConsolidada/AfectacionBancoCierreDiarioPrepago";
                RestResponse? respuestaBearer = _integraciones.SendRequest(HttpMethod.Post, ApiUrl,
                    headers: new Dictionary<string, string>() { { "Content-Type", $"application/json" }, { "Usuario", "EventBridgePPago" }, { "Origen", _configuration.GetRequiredSection("IdOrigenController").Value ?? string.Empty } },
                    content: datosAfectacion);


                Console.WriteLine("***************Afectando Caja CONTROLLER***************");
                Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(respuestaBearer));

                if (respuestaBearer == null || respuestaBearer.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    throw new ArgumentException("Error consumiendo el servicio error: " + respuestaBearer?.StatusCode);
                }
            }
            catch
            {
                throw new ArgumentException("Error consumiendo servicio FacturacionConsolidada/AfectacionBancoCierreDiarioPrepago");
            }
        }

        /// <summary>
        /// Método que realiza la insercci´n de una solciitud de tranferencia
        /// </summary>
        /// <param name="Datos"></param>
        /// <param name="IdCuentaPrepago"></param>
        /// <param name="IdMovimiento"></param>
        /// <param name="IdSolicitudTransferencia"></param>
        /// <param name="ActualizarRegistro"></param>
        /// <param name="CodigoCTP"></param>
        /// <returns></returns>
        public long InsertarSolicitudTransferenciaDB(RequestSolicitarTransaccion? Datos, long IdCuentaPrepago, long IdMovimiento = 0, long IdSolicitudTransferencia = 0, bool ActualizarRegistro = false, string CodigoCTP = "")
        {
            if (Datos != null)
            {
                SolicitudTransferenciaPrp? DatosSolicitud;
                if (!ActualizarRegistro)
                {
                    DatosSolicitud = new()
                    {
                        StpIdSolicitudTransferencia = IdSolicitudTransferencia,
                        StpIdPrePagoCliente = IdCuentaPrepago,
                        StpIdMovimiento = IdMovimiento == 0 ? null : IdMovimiento,
                        StpValor = Datos.Valor,
                        StpBancoTransferencia = Datos.IdBancoTercero + " " + Datos.NombreBancoTercero,
                        StpTipoCuentaTransferencia = Datos.TipoCuentaTercero + " " + Datos.NombreTipoCuentaTercero,
                        StpNumeroCuentaTransferencia = Datos.NumeroCuentaTercero,
                        StpClienteTransferencia = Datos.NombresTercero,
                        StpDocumentoClienteTransferencia = Datos.NumeroDocumentoTercero,
                        StpFechaSolicitud = _utilidades.ObtenerFechaColombia(),
                        StpIdEstadoMovimiento = (short)EnumEstadoMovimiento.EnProceso
                    };
                    IdSolicitudTransferencia = _repositorio.InsertarSolicitudTransferencia(DatosSolicitud);
                }
                else
                {
                    DatosSolicitud = _repositorio.ConsultarSolicitudTransferencia(IdSolicitudTransferencia);
                    if (DatosSolicitud != null)
                    {
                        DatosSolicitud.StpIdMovimiento = IdMovimiento == 0 ? null : IdMovimiento;
                        DatosSolicitud.StpIdSolicitudCpx = CodigoCTP;
                        IdSolicitudTransferencia = _repositorio.ActualizarSolicitudTransferencia(DatosSolicitud);
                    }
                }
            }
            return IdSolicitudTransferencia;
        }

        /// <summary>
        /// Método que consulta las cuentas bancarias que tienen una trasnsacción en proceso
        /// </summary>
        /// <param name="TipoDocumento"></param>
        /// <param name="NumneroDocumento"></param>
        /// <returns></returns>
        public RespuestaGeneral<ResponseCuentaBancariaEnProceso> ConsultarCuentaBancariaConMovimientoEnProceso(RequestCuentaBancariaEnProceso Usuario)
        {

            RespuestaGeneral<ResponseCuentaBancariaEnProceso> Resultado = new();

            try
            {
                long idClientePrepago = _repositorio.ConsultarIdCuentaPrepago(Usuario.TipoDocumento, Usuario.NumeroDocumento, (short)Usuario.TipoPrepago);

                if (idClientePrepago == 0)
                {
                    throw new Exception("Cliente no encontrado");
                }

                SolicitudTransferenciaPrp? CuentaEnProcesoUsuario = _repositorio.ConsultarCuentaBancariaEnProcesoUsuario(idClientePrepago);
                if (CuentaEnProcesoUsuario != null)
                {
                    Resultado.Resultado = new ResponseCuentaBancariaEnProceso()
                    {
                        BancoTransferencia = CuentaEnProcesoUsuario.StpBancoTransferencia,
                        DocumentoClienteTransferencia = CuentaEnProcesoUsuario.StpDocumentoClienteTransferencia,
                        IdEstadoMovimiento = CuentaEnProcesoUsuario.StpIdEstadoMovimiento,
                        IdMovimiento = CuentaEnProcesoUsuario.StpIdMovimiento ?? 0,
                        IdSolicitudTransferencia = CuentaEnProcesoUsuario.StpIdSolicitudTransferencia,
                        NumeroCuentaTransferencia = CuentaEnProcesoUsuario.StpNumeroCuentaTransferencia,
                        TipoCuentaTransferencia = CuentaEnProcesoUsuario.StpTipoCuentaTransferencia
                    };
                }
            }
            catch (Exception ex)
            {
                Resultado.Error = true;
                Resultado.Mensaje = ex.Message;
            }

            return Resultado;
        }
    }
}
