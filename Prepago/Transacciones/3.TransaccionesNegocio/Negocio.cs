using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio.Negocio.Interface;
using _4.TransaccionesDatos.Datos.Interface;
using _6.TransaccionesTransversal.Cache;
using _6.TransaccionesTransversal.Diccionario;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace _3.TransaccionesNegocio.Negocio
{
    public class Negocio(IRepositorio _repositorio, IUtilidades _utilidades, IIntegraciones _integraciones, IConfiguration _configuration, ITransferenciaCache _transferenciaCache, ITorreNotificacionService _torreNotificacionService) : INegocio
    {
        /// <summary>
        /// Método que realiza la validación si se realiza la creación de una cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns>Objeto con el resultado de la operaciópn true para activación de cuenta prepago</returns>
        public RespuestaGeneral<string> ActivarCuentaPrepago(RequestClientePrepago DatosClientePrepago)
        {
            RespuestaGeneral<string> Respuesta = new();

            long IdCuentasPrepago = _repositorio.ConsultarIdCuentaPrepago(DatosClientePrepago.TipoDocumento.ToString(), DatosClientePrepago.NumeroDocumento, (short)DatosClientePrepago.TipoPrepago);
            bool crearCuenta = false;

            if (IdCuentasPrepago == 0)
            {
                crearCuenta = true;
            }
            else
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "El cliente ya tiene una cuenta Inter Pay de tipo " + DatosClientePrepago.TipoPrepago;
            }

            if (crearCuenta)
            {
                Respuesta.Resultado = CrearCuentaPrepago(DatosClientePrepago);
            }

            return Respuesta;
        }

        /// <summary>
        /// Método que realiza la actualizacion de una cuenta prepago
        /// </summary>
        /// <param name="DatosClientePrepago">Datos relacionados de la cuenta</param>
        /// <returns>Objeto con el resultado de la operaciópn true para activación de cuenta prepago</returns>
        public RespuestaGeneral<string> ActualizarClientePrepago(RequestClientePrepago DatosClientePrepago)
        {
            RespuestaGeneral<string> Respuesta = new();

            ClientePrp? ObjetoCliente = _repositorio.ConsultarCliente(DatosClientePrepago.TipoDocumento.ToString(), DatosClientePrepago.NumeroDocumento);

            if (ObjetoCliente != null)
            {
                ObjetoCliente.CppPrimerNombre = DatosClientePrepago.PrimerNombre ?? string.Empty;
                ObjetoCliente.CppPrimerApellido = DatosClientePrepago.PrimerApellido ?? string.Empty;
                ObjetoCliente.CppSegundoNombre = DatosClientePrepago.SegundoNombre ?? string.Empty;
                ObjetoCliente.CppSegundoApellido = DatosClientePrepago.SegundoApellido ?? string.Empty;
                ObjetoCliente.CppNumeroCelular = DatosClientePrepago.Celular ?? string.Empty;
                ObjetoCliente.CppCorreoElectronico = DatosClientePrepago.Correo ?? string.Empty;
                ObjetoCliente.CppUsuarioModificacion = DatosClientePrepago.Usuario ?? string.Empty;
                ObjetoCliente.CppFechaModificacion = _utilidades.ObtenerFechaColombia();

                Respuesta.Resultado = _repositorio.ActualizarCliente(ObjetoCliente).ToString();
            }
            else
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "El cliente no tiene una cuenta Inter Pay de tipo " + DatosClientePrepago.TipoPrepago;
            }

            return Respuesta;
        }
          /// <summary>
        /// Método que permite realizar el registro de un movimientoi
        /// </summary>
        /// <param name="DatosMovimiento">Información base del movimiento</param>
        /// <returns>Id Del movimiento</returns>
        public RespuestaGeneral<long> GenerarMovimiento(RequestMovimiento? DatosMovimiento, RecargaInterPayPrp? DatosRecarga = null)
        {
            RespuestaGeneral<long> respuesta = new();

            if (DatosMovimiento == null)
            {
                respuesta.Error = true;
                respuesta.Mensaje = "No se encontraron datos para ingresar al modelo";
            }
            else
            {
                long IdCuentaPrepago = _repositorio.ConsultarIdCuentaPrepago(DatosMovimiento.TipoDocumento.ToString(), DatosMovimiento.NumeroDocumento, (short)DatosMovimiento.TipoPrepago);

                if (IdCuentaPrepago > 0)
                {
                    if (DatosMovimiento.TipoMovimiento == EnumTipoMovimiento.DevolucionPagoCasa && DatosMovimiento.DetallePago != null)
                    {
                        long idMovimientoExistente = ValidarMovimientoDuplicado(DatosMovimiento, IdCuentaPrepago);

                        if (idMovimientoExistente > 0)
                        {
                            respuesta.Resultado = idMovimientoExistente;
                            respuesta.Error = false;
                            respuesta.Mensaje = "El pago de esta guía ya se encontraba procesado exitosamente.";
                            respuesta.StatusCode = (int)HttpStatusCode.OK;
                            return respuesta;
                        }
                    }

                    decimal SaldoActual = _repositorio.ConsultarSaldo(IdCuentaPrepago);

                    TipoMovimientoPrp? TipoMovimiento = _repositorio.ObtenertiposMovimientos().FirstOrDefault(x => x.TmppIdTipoMovimiento == (short)DatosMovimiento.TipoMovimiento);
                    decimal ValorMovimiento = TipoMovimiento?.TmppIdTipoMovimientoContable == 1 ? DatosMovimiento.Valor * -1 : DatosMovimiento.Valor;

                    if (SaldoActual + ValorMovimiento >= 0)
                    { 
                        //completar descripciones para el tipo de movimiento -reutilizable para cualquier controller
                        CompletarDescripcionesMovimiento(DatosMovimiento);

                        MovimientoPrp DatosMovimientoRepositorio = new()
                        {
                            MppIdPrePagoCliente = IdCuentaPrepago,
                            MppIdTipoMovimiento = (short)DatosMovimiento.TipoMovimiento,
                            MppFecha = _utilidades.ObtenerFechaColombia(),
                            MppDescripcionCorta = DatosMovimiento?.DescripcionCorta ?? string.Empty,
                            MppDescripcion = DatosMovimiento?.Descripcion ?? string.Empty,
                            MppValor = ValorMovimiento,
                            MppBancoTransferencia = DatosMovimiento?.Banco,
                            MppTipoCuentaTransferencia = DatosMovimiento?.TipoCuenta,
                            MppNumeroCuentaTransferencia = DatosMovimiento?.NumeroCuenta,
                            MppDetallePago = DatosMovimiento?.DetallePago == null ? string.Empty : JsonSerializer.Serialize(DatosMovimiento.DetallePago),
                            MppNumeroAprobacion = DatosMovimiento?.NumeroAprobacion,
                            MppUsuarioCreacion = DatosMovimiento?.Usuario ?? string.Empty,
                            MppIdAplicacion = DatosMovimiento == null ? 0 : DatosMovimiento.IdAplicacion,
                            MppClienteTransferencia = DatosMovimiento?.ClienteTransferencia,
                            MppDocumentoClienteTransferencia = DatosMovimiento?.DocumentoClienteTransferecia,
                            MppMotivoRechazo = DatosMovimiento?.MotivoRechazo,
                            MppIdMovimientoReverso = DatosMovimiento?.IdMovimientoReverso,
                            MppFranquiciaAprobacion = DatosMovimiento?.FranquiciaAprobacion,
                            MppReportadoAcajaBanco = DatosMovimiento?.ReportadoAcajaBanco,
                        };

                        MovimientoCajaInterpayPrp DatosCajaInterpay = new()
                        {
                            MciIdTipoMovimiento = (short)DatosMovimiento.TipoMovimiento,
                            MciFecha = DatosMovimientoRepositorio.MppFecha,
                            MciIdPrepagoCliente = IdCuentaPrepago,
                            MciUsuarioCreacion = DatosMovimiento?.Usuario ?? string.Empty
                        };

                        if (TipoMovimiento?.TmppIdTipoMovimientoContableNavigation.TmcppIdTipoMovimientoContable == 1)
                        {
                            DatosCajaInterpay.MciValorIngreso = (ValorMovimiento * -1);
                        }
                        else
                        {
                            DatosCajaInterpay.MciValorEgreso = (ValorMovimiento * -1);
                        }

                        //Se registra la informacion en la tablas de movimientos y de CajaInterpay
                        respuesta.Resultado = _repositorio.IngresarMovimientoCompleto(DatosMovimientoRepositorio, DatosCajaInterpay, DatosRecarga);
                    }
                    else
                    {
                        respuesta.Mensaje = DatosMovimiento.TipoMovimiento == EnumTipoMovimiento.PagoGuiaPOS || DatosMovimiento.TipoMovimiento == EnumTipoMovimiento.PagoGuiaAPP ? "No tiene saldo suficiente en la cuenta Inter Pay" : "El monto a transferir excede el saldo";
                        respuesta.Error = true;
                        return respuesta;
                    }
                }
                else
                {
                    respuesta.Error = true;
                    respuesta.Mensaje = "No se encontró cuenta Inter Pay asociada al número de documento";
                }
            }
            return respuesta;
        }


        private long ValidarMovimientoDuplicado(RequestMovimiento datosMovimiento, long idCuentaPrepago)
        { 
            string detallePago = JsonSerializer.Serialize(datosMovimiento.DetallePago);

            return _repositorio.ConsultarMovimientoDuplicado(
                idCuentaPrepago,
                (short)datosMovimiento.TipoMovimiento,
                detallePago
            );      
        }

        /// <summary>
        /// Completar las descripciones de un RequestMovimiento con base en el tipo de movimiento.
        /// Centraliza la lógica para reutilizar en nuevos controladores ejm PayZen
        /// </summary>
        private static void CompletarDescripcionesMovimiento(RequestMovimiento DatosMovimiento)
        {
            switch (DatosMovimiento.TipoMovimiento)
            {
                case EnumTipoMovimiento.RecargaQR:
                    DatosMovimiento.Descripcion = "Recarga";
                    DatosMovimiento.DescripcionCorta = "Recarga QR";
                    break;
                case EnumTipoMovimiento.RecargaNequi:
                    DatosMovimiento.Descripcion = "Recarga";
                    DatosMovimiento.DescripcionCorta = "Recarga Nequi";
                    break;
                case EnumTipoMovimiento.RecargaPayZen:
                    DatosMovimiento.Descripcion = "Recarga";
                    DatosMovimiento.DescripcionCorta = "Recarga PayZen";
                    break;
                case EnumTipoMovimiento.PagoGuiaPOS:
                    DatosMovimiento.Descripcion = "Pago Inter Pay";
                    DatosMovimiento.DescripcionCorta = "Pago Inter Pay POS";
                    break;
                case EnumTipoMovimiento.PagoGuiaAPP:
                    DatosMovimiento.Descripcion = "Pago Inter Pay";
                    DatosMovimiento.DescripcionCorta = "Pago Inter Pay APP";
                    break;
                case EnumTipoMovimiento.DevolucionPagoCasa:
                    DatosMovimiento.Descripcion = "Devolución";
                    DatosMovimiento.DescripcionCorta = "Devolución Pago en Casa";
                    break;
                case EnumTipoMovimiento.TransferenciaCuentaBancaria:
                    DatosMovimiento.Descripcion = "Transferencia";
                    DatosMovimiento.DescripcionCorta = "Transferencia bancaria";
                    break;
                case EnumTipoMovimiento.RerversoTransferenciaCuentaBancaria:
                    DatosMovimiento.Descripcion = "Reverso";
                    DatosMovimiento.DescripcionCorta = "Reverso";
                    break;
                case EnumTipoMovimiento.DevolucionGuiaAnulada:
                    DatosMovimiento.Descripcion = "Anulación";
                    DatosMovimiento.DescripcionCorta = "Anulación guía por APP o POS";
                    break;
                case EnumTipoMovimiento.RecargaPayzenTD_TC:
                    DatosMovimiento.Descripcion = "Recarga";
                    DatosMovimiento.DescripcionCorta = "Recarga PayZen TD/TC";
                    break;
                case EnumTipoMovimiento.RecargaPayzenPSE:
                    DatosMovimiento.Descripcion = "Recarga";
                    DatosMovimiento.DescripcionCorta = "Recarga PayZen PSE";
                    break;
                case EnumTipoMovimiento.TransferenciaInterPay:
                    DatosMovimiento.Descripcion = "Transferencia";
                    DatosMovimiento.DescripcionCorta = "Transferencia Inter Pay";
                    break;
                case EnumTipoMovimiento.DepósitoTransferenciaInterPay:
                    DatosMovimiento.Descripcion = "Depósito Transferencia";
                    DatosMovimiento.DescripcionCorta = "Depósito Transferencia Inter Pay";
                    break;
                case EnumTipoMovimiento.AjusteEgresoTransaccionDuplicada:
                    DatosMovimiento.Descripcion = "Ajuste egreso transacción duplicada";
                    DatosMovimiento.DescripcionCorta = "Ajuste egreso transacción duplicada";
                    break;
                case EnumTipoMovimiento.DescuentoPorCambioEstado:
                    DatosMovimiento.Descripcion = "Descuento por cambio de estado";
                    DatosMovimiento.DescripcionCorta = "Descuento por cambio de estado";
                    break;
                default:
                    DatosMovimiento.Descripcion = string.Empty;
                    DatosMovimiento.DescripcionCorta = string.Empty;
                    break;
            }
        }


        /// <summary>
        /// Métrodo que permite realizar las validaciones para la generación de un codigo otp
        /// </summary>
        /// <param name="DatosMovimiento">Datos para generar codigo otp y envio de mensajes</param>
        /// <returns></returns>
        public RespuestaGeneral<ResponseEnvioMensajeTransaccional> GenerarMensajeOTP(RequestEnvioMensajeTransaccional DatosEnvio)
        {
            RespuestaGeneral<ResponseEnvioMensajeTransaccional> respuestaGeneral = new();

            try
            {
                int maxMensajesEnviadosCodTrans = Convert.ToInt32(ObtenerParametrosRepositorio("maxMensajesEnviadosCodTrans"));
                int tiempoBloqueoEnvioCodTrans = Convert.ToInt32(ObtenerParametrosRepositorio("tiempoBloqueoEnvioCodTrans"));
                int tiempoExpiracionCodTrans = Convert.ToInt32(ObtenerParametrosRepositorio("tiempoExpiracionCodTrans"));

                respuestaGeneral.Resultado = new()
                {
                    EstadosValidacionEnvioCodigoTransaccional = new(),
                    TiempoBloqueoEnvioMensajes = tiempoBloqueoEnvioCodTrans,
                    TiempoExpiracionCodigoTransaccional = tiempoExpiracionCodTrans,
                    MaxMensajesEnviadosCodTrans = maxMensajesEnviadosCodTrans
                };

                DetalleCliente? DatosCuentaPrepago = _repositorio.ConsultarCuentaPrepago(DatosEnvio.TipoDocumento.ToString(), DatosEnvio.NumeroDocumento ?? string.Empty, (short)DatosEnvio.TipoPrepago, (short)EnumEstadoPrepago.Activo);
                CodigoTransaccionalPrepagoPrp CodigoTransaccional = MapearObjetoCodigoTransaccionalPrepagoPrp(DatosCuentaPrepago);

                if(CodigoTransaccional == null || DatosCuentaPrepago == null)
                {
                    respuestaGeneral.Error = true;
                    respuestaGeneral.Mensaje = "No se encontró cuenta Inter Pay asociada al número de documento";
                    return respuestaGeneral;
                }

                TimeSpan? tiempoTranscurrido = _utilidades.ObtenerFechaColombia() - CodigoTransaccional?.CtpFechaGeneracionCodigoTransaccional;
                bool InsertarRegistroNuevo = CodigoTransaccional?.CtpIdCodigo == 0;
                CodigoTransaccionalPrepagoPrp ObjetoEnviado = new();

                // Usuario bloqueado
                if (CodigoTransaccional.CtpEnviosCodigosTransaccionalesBloqueado)
                {
                    // Listo para desbloqueo pues ya pasó el tiempo
                    if (tiempoBloqueoEnvioCodTrans <= tiempoTranscurrido?.TotalSeconds)
                    {
                        // Desbloqueo para envio de mensajes seguidos
                        CodigoTransaccional.CtpEnviosCodigosTransaccionalesBloqueado = false;
                        CodigoTransaccional.CtpCantidadCodigosTransaccionalesEnviados = 0;
                        _repositorio.ActualizarDatosCodigoOTP(CodigoTransaccional);

                        // Envio mensaje
                        ObjetoEnviado = GenerarMensajeria(DatosEnvio.TipoEnvio, tiempoExpiracionCodTrans, InsertarRegistroNuevo, CodigoTransaccional, DatosEnvio.TipoEnvio, DatosCuentaPrepago, DatosEnvio.TipoProcesoEnvio).Result;
                        respuestaGeneral.Resultado.EstadosValidacionEnvioCodigoTransaccional = EnumEstadosEnvioCodigoTransaccional.EnviadoCorrectamente;
                        respuestaGeneral.Resultado.FechaCreacionCodigo = ObjetoEnviado.CtpFechaGeneracionCodigoTransaccional;
                    }
                    else
                    {
                        // Continua bloqueado para envio de mensajes
                        respuestaGeneral.Error = true;
                        respuestaGeneral.Resultado.EstadosValidacionEnvioCodigoTransaccional = EnumEstadosEnvioCodigoTransaccional.BloqueadoEnvios;
                        respuestaGeneral.Mensaje = $"Error en la generación del código OTP, error: {EnumEstadosEnvioCodigoTransaccional.BloqueadoEnvios}";
                    }
                    return respuestaGeneral;
                }


                if (tiempoBloqueoEnvioCodTrans >= tiempoTranscurrido?.TotalSeconds && maxMensajesEnviadosCodTrans <= CodigoTransaccional.CtpCantidadCodigosTransaccionalesEnviados)
                {
                    /// Bloqueado por superar envios seguidos
                    CodigoTransaccional.CtpEnviosCodigosTransaccionalesBloqueado = true;
                    _repositorio.ActualizarDatosCodigoOTP(CodigoTransaccional);
                    respuestaGeneral.Mensaje = $"Error en la generación del código OTP, error: {EnumEstadosEnvioCodigoTransaccional.BloqueadoEnvios}";
                    respuestaGeneral.Error = true;
                    respuestaGeneral.Resultado.EstadosValidacionEnvioCodigoTransaccional = EnumEstadosEnvioCodigoTransaccional.BloqueadoEnvios;
                    return respuestaGeneral;
                }


                if (tiempoBloqueoEnvioCodTrans <= tiempoTranscurrido?.TotalSeconds)
                {
                    // Desbloqueo para envio de mensajes seguidos ya que el tiempo ha pasado de lo parametrizado y reinicia el contador
                    CodigoTransaccional.CtpCantidadCodigosTransaccionalesEnviados = 0;
                    CodigoTransaccional.CtpEnviosCodigosTransaccionalesBloqueado = false;
                    _repositorio.ActualizarDatosCodigoOTP(CodigoTransaccional);
                }

                ObjetoEnviado = GenerarMensajeria(DatosEnvio.TipoEnvio, tiempoExpiracionCodTrans, InsertarRegistroNuevo, CodigoTransaccional, DatosEnvio.TipoEnvio, DatosCuentaPrepago, DatosEnvio.TipoProcesoEnvio).Result;
                respuestaGeneral.Resultado.EstadosValidacionEnvioCodigoTransaccional = EnumEstadosEnvioCodigoTransaccional.EnviadoCorrectamente;
                respuestaGeneral.Resultado.FechaCreacionCodigo = ObjetoEnviado.CtpFechaGeneracionCodigoTransaccional;             

            }
            catch(Exception ex)
            {
                respuestaGeneral.Error = true;
                respuestaGeneral.Mensaje = $"Error en la generación del código OTP, error: {ex.Message}";
            }

            return respuestaGeneral;
        }

        /// <summary>
        /// Método que permite validar si se puede realizar la generación de un movimiento
        /// También permite la validación de un código otp
        /// </summary>
        /// <param name="DatosPagoPrepago">Datos para generar codigo otp y envio de mensajes</param>
        /// <returns></returns>
        public RespuestaGeneral<ResponsePagarPrepago> ValidarGenerarMovimiento(RequestPagarPrepago DatosPagoPrepago)
        {
            RespuestaGeneral<ResponsePagarPrepago> RespuestaValidacion = new()
            {
                Resultado = new()
                {
                    TiempoBloqueoEnvioCodTrans = Convert.ToInt32(ObtenerParametrosRepositorio("tiempoBloqueoEnvioCodTrans"))
                }
            };

            DetalleCliente? DatosClienteCodigoOTP = _repositorio.ConsultarCuentaPrepago(DatosPagoPrepago.TipoDocumento.ToString(), DatosPagoPrepago.NumeroDocumento, (short)DatosPagoPrepago.TipoPrepago, (short)EnumEstadoPrepago.Activo);
            Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime> respuestaValidacionCodigo = ValidacionCodigoTransaccional(DatosClienteCodigoOTP, DatosPagoPrepago.CodigoOTP.ToString(), true);

            switch (respuestaValidacionCodigo.Item1)
            {
                case EnumEstadosValidacionCodigoTransaccional.CodigoIncorrecto:
                case EnumEstadosValidacionCodigoTransaccional.TiempoExpiradoDelCodigo:
                case EnumEstadosValidacionCodigoTransaccional.MaximoIntentosFallidosPermitidos:
                case EnumEstadosValidacionCodigoTransaccional.CodigoYaValidado:
                    RespuestaValidacion.Error = true;
                    RespuestaValidacion.Mensaje = $"Error en la validación del código OTP, error: {respuestaValidacionCodigo.Item1}";
                    RespuestaValidacion.Resultado = new()
                    {
                        EstadosValidacionEnvioCodigoTransaccional = respuestaValidacionCodigo.Item1,
                        FechaCreacionCodigo = respuestaValidacionCodigo.Item2
                    };
                    break;
                case EnumEstadosValidacionCodigoTransaccional.CodigoCorrecto:

                    RequestMovimiento? DatosMovimiento = MapearObjetoRequestMovimiento(DatosPagoPrepago);
                    RespuestaGeneral<long> RespuestaGeneracionMovimiento = GenerarMovimiento(DatosMovimiento);
                    if (RespuestaGeneracionMovimiento.Error)
                    {
                        RespuestaValidacion.Error = true;
                        RespuestaValidacion.Mensaje = RespuestaGeneracionMovimiento.Mensaje;
                        RespuestaValidacion.Resultado = new() { EstadosValidacionEnvioCodigoTransaccional = EnumEstadosValidacionCodigoTransaccional.ErrorValidandoMovimiento, FechaCreacionCodigo = respuestaValidacionCodigo.Item2 };
                    }
                    else
                    {
                        RespuestaValidacion.Resultado.IdMovimiento = RespuestaGeneracionMovimiento.Resultado;
                        RespuestaValidacion.Resultado.PagoRealizado = true;
                        RespuestaValidacion.Resultado.FechaCreacionCodigo = respuestaValidacionCodigo.Item2;
                        RespuestaValidacion.Resultado.EstadosValidacionEnvioCodigoTransaccional = respuestaValidacionCodigo.Item1;
                        string? correoOCelular = (DatosPagoPrepago.TipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms) ? DatosClienteCodigoOTP?.NumeroCelular : DatosClienteCodigoOTP?.CorreoElectronico;
                        GenerarMensajeConfirmacionPagoPrepago(DatosPagoPrepago.TipoEnvio, correoOCelular, DatosPagoPrepago.Valor, DatosClienteCodigoOTP?.PrimerNombre);
                    }
                    break;
                default:
                    break;
            }
            return RespuestaValidacion;
        }

        /// <summary>
        /// Método que permite realizar la anulación de un pago de guía
        /// </summary>
        /// <param name="DatosAnulacion">Objeto de datos con información de la guia</param>
        /// <returns>Reespuesta de la transacción con número de movimiento</returns>
        public RespuestaGeneral<ResponseAnulacion> GenerarAnulacionGuia(RequestAnulacion DatosAnulacion)
        {
            RespuestaGeneral<ResponseAnulacion> Respuesta = new();

            if (DatosAnulacion == null || DatosAnulacion.NumeroGuia == null)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontraron datos para ingresar al modelo";
                return Respuesta;
            }

            bool TieneGuiaAnulada = _repositorio.ConsultarGuiaTieneAnulacion(DatosAnulacion.NumeroGuia);

            if (TieneGuiaAnulada)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "La guía ya tiene una anulación registrada";
                return Respuesta;
            }

            ResponseInformacionGuia? DatosGuia = _repositorio.ConsultarInfomacionGuia(DatosAnulacion.NumeroGuia);
            if (DatosGuia == null)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontró registro de la guía para realizar la anulación";
                return Respuesta;
            }


            if (DatosAnulacion.TipoDocumento.ToString() != DatosGuia?.TipoDocumento
                || DatosAnulacion.NumeroDocumento != DatosGuia?.NumeroDocumento
                || (short)DatosAnulacion.TipoPrepago != DatosGuia?.TipoPrepago)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "El número o tipo de documento no corresponde al cliente asociado en la guia";
                return Respuesta;
            }

            RequestMovimiento? DatosMovimiento = MapearObjetoRequestMovimiento(DatosAnulacion, DatosGuia?.Valor ?? 0);
            RespuestaGeneral<long> RespuestaGeneracionMovimiento = GenerarMovimiento(DatosMovimiento);
            if (RespuestaGeneracionMovimiento.Error)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = RespuestaGeneracionMovimiento.Mensaje;
            }
            else
            {
                Respuesta.Mensaje = "Anulación exitosa";
                Respuesta.Resultado = new()
                {
                    IdMovimiento = RespuestaGeneracionMovimiento.Resultado
                };
            }

            return Respuesta;
        }

        /// <summary>
        /// Método que permite realizar la devolucion por estado de retracto de un pago de guía
        /// </summary>
        /// <param name="DatosDevolucion"></param>
        /// <returns></returns>
        public RespuestaGeneral<ResponseDevolucionPorCambioDeEstado> GenerarDevolucionPorCambioDeEstado(RequestDevolucionPorCambioDeEstado DatosDevolucion)
        {
            RespuestaGeneral<ResponseDevolucionPorCambioDeEstado> Respuesta = new();

            if (DatosDevolucion.NumeroGuia == null)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontraron datos para ingresar al modelo";
                return Respuesta;
            }

            bool TieneGuiaDevolucion = _repositorio.ConsultarGuiaTieneDevolucionPorCambioDeEstado(DatosDevolucion.NumeroGuia);

            if (TieneGuiaDevolucion)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "La guía ya tiene un descuento por cambio de estado registrado";
                return Respuesta;
            }

            ResponseInformacionGuia? DatosGuia = _repositorio.ConsultarInfomacionGuia(DatosDevolucion.NumeroGuia);
            if (DatosGuia == null)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontró registro de la guía para realizar el descuento por cambio de estado";
                return Respuesta;
            }


            if (DatosDevolucion.TipoDocumento.ToString() != DatosGuia?.TipoDocumento
                || DatosDevolucion.NumeroDocumento != DatosGuia?.NumeroDocumento
                || (short)DatosDevolucion.TipoPrepago != DatosGuia?.TipoPrepago)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "El número o tipo de documento no corresponde al cliente asociado en la guia";
                return Respuesta;
            }

            RequestMovimiento? DatosMovimiento = MapearObjetoRequestMovimiento(DatosDevolucion, DatosGuia?.Valor ?? 0);
            RespuestaGeneral<long> RespuestaGeneracionMovimiento = GenerarMovimiento(DatosMovimiento);
            if (RespuestaGeneracionMovimiento.Error)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = RespuestaGeneracionMovimiento.Mensaje;
            }
            else
            {
                Respuesta.Mensaje = "Descuento por cambio de estado exitoso";
                Respuesta.Resultado = new()
                {
                    IdMovimiento = RespuestaGeneracionMovimiento.Resultado
                };
            }

            return Respuesta;
        }

        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="IdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado)
        {
            _repositorio.MarcarRegistroCajaBancoAuxiliar(ListaIdSolicitudCxP, Estado);
        }

        /// <summary>
        /// Marca el registro de un movimiento como reportado a caja banco auxiliar.
        /// Busca el movimiento asociado a la solicitud de transferencia identificada por el IdSolicitudCxP,
        /// y si existe, actualiza el campo MppReportadoAcajaBanco a 1 y guarda los cambios en la base de datos.
        /// </summary>
        /// <param name="IdSolicitudCxP">Identificador de la solicitud de cuentas por pagar (CPX).</param>
        public void MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(List<string> ListaIdSolicitudCxP, ulong Estado)
        {
            _repositorio.MarcarRegistroReversoTransferenciaCajaBancoAuxiliar(ListaIdSolicitudCxP, Estado);
        }

        #region Métodos privados

        /// <summary>
        /// Método que permite el mapeo e insercción de ActivarCuentaPrepago
        /// </summary>
        /// <param name="DatosClientePrepago">Datos para el mapeo de ceunta prepago</param>
        private string CrearCuentaPrepago(RequestClientePrepago DatosClientePrepago)
        {
            string IUC = GenerarNumero(DatosClientePrepago?.TipoDocumento.ToString(), DatosClientePrepago?.NumeroDocumento, DatosClientePrepago?.TipoPrepago.ToString(), DatosClientePrepago?.PrimerNombre, DatosClientePrepago?.PrimerApellido);

            ClientePrp ObjetoCliente = new()
            {
                CppPrimerNombre = DatosClientePrepago?.PrimerNombre ?? string.Empty,
                CppPrimerApellido = DatosClientePrepago?.PrimerApellido ?? string.Empty,
                CppSegundoNombre = DatosClientePrepago?.SegundoNombre ?? string.Empty,
                CppSegundoApellido = DatosClientePrepago?.SegundoApellido ?? string.Empty,
                CppIdTipoDocumento = DatosClientePrepago?.TipoDocumento.ToString() ?? string.Empty,
                CppNumeroDocumento = DatosClientePrepago?.NumeroDocumento ?? string.Empty,
                CppNumeroCelular = DatosClientePrepago?.Celular ?? string.Empty,
                CppCorreoElectronico = DatosClientePrepago?.Correo ?? string.Empty,
                CppUsuarioCreacion = DatosClientePrepago?.Usuario ?? string.Empty,
            };

            PrepagoClientePrp ObjetoClientePrepago = new()
            {
                PpcIdTipoPrepago = (short)(DatosClientePrepago?.TipoPrepago ?? 0),
                PpcIdEstadoPrepago = (short)EnumEstadoPrepago.Activo,
                PpcIuc = IUC
            };

            _repositorio.ActivarCuentaPrepago(ObjetoCliente, ObjetoClientePrepago);

            return IUC;
        }

        /// <summary>
        /// Método que genera el código único para las cuenta prepago
        /// </summary>
        /// <param name="campo1"></param>
        /// <param name="campo2"></param>
        /// <param name="campo3"></param>
        /// <param name="campo4"></param>
        /// <returns></returns>
        private static string GenerarNumero(string? campo1, string? campo2, string? campo3, string? campo4, string? campo5)
        {
            // Concatenar los 4 campos en una cadena
            string concatenacion = campo1 + campo2 + campo3 + campo4 + campo5 + "Inter Pay";
            string Codigo;

            // Calcular el hash SHA-256
            byte[] inputBytes = Encoding.UTF8.GetBytes(concatenacion);
            byte[] hashBytes = SHA256.HashData(inputBytes);

            // Tomar los últimos 8 bytes del hash y convertirlos a un número entero
            long generatedCode = BitConverter.ToInt64(hashBytes, hashBytes.Length - 8);

            // Asegurarse de que el número tenga 10 dígitos
            generatedCode = Math.Abs(generatedCode % 10000000000);

            if (generatedCode.ToString().Length > 10)
            {
                Codigo = generatedCode.ToString()[..10];
            }
            else if (generatedCode.ToString().Length < 10)
            {
                Codigo = generatedCode.ToString("D10");
            }
            else
            {
                Codigo = generatedCode.ToString();
            }

            return Codigo;
        }

        /// <summary>
        /// Validacion de codigo transaccional
        /// </summary>
        /// <param name="numeroDocumento"></param>
        /// <param name="tipoDocumento"></param>
        /// <param name="codigoTransaccional"></param>
        /// <returns></returns>
        private Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime> ValidacionCodigoTransaccional(DetalleCliente? DatosClienteCodigoOTP, string CodigoOTP, bool MarcarComoTerminado = false)
        {
            Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime> RespuestaValidacion;
            // Obtencion de parametros
            int tiempoExpiracionCodTrans = Convert.ToInt32(ObtenerParametrosRepositorio("tiempoExpiracionCodTrans"));
            int maxIntentosFallidosCodTrans = Convert.ToInt32(ObtenerParametrosRepositorio("maxIntentosFallidosCodTrans"));
            CodigoTransaccionalPrepagoPrp mensajeTransaccional = MapearObjetoCodigoTransaccionalPrepagoPrp(DatosClienteCodigoOTP);

            TimeSpan tiempoTranscurrido = _utilidades.ObtenerFechaColombia() - mensajeTransaccional.CtpFechaGeneracionCodigoTransaccional;

            if (maxIntentosFallidosCodTrans <= mensajeTransaccional.CtpIntentosFallidosCodigoTransaccional)
            {
                //Maximo de codigos fallidos
                RespuestaValidacion = new Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>(EnumEstadosValidacionCodigoTransaccional.MaximoIntentosFallidosPermitidos, mensajeTransaccional.CtpFechaGeneracionCodigoTransaccional);
                return RespuestaValidacion;
            }
            
            if (mensajeTransaccional.CtpCodigoConfirmacionTransaccional != CodigoOTP.ToString())
            {
                //Codigo incorrecto
                mensajeTransaccional.CtpIntentosFallidosCodigoTransaccional++;
                _repositorio.ActualizarDatosCodigoOTP(mensajeTransaccional);
                RespuestaValidacion = new Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>(EnumEstadosValidacionCodigoTransaccional.CodigoIncorrecto, mensajeTransaccional.CtpFechaGeneracionCodigoTransaccional);
                return RespuestaValidacion;
            }
            
            if (tiempoExpiracionCodTrans <= tiempoTranscurrido.TotalSeconds)
            {
                //Validacion de tiempo de expiracion
                RespuestaValidacion = new Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>(EnumEstadosValidacionCodigoTransaccional.TiempoExpiradoDelCodigo, mensajeTransaccional.CtpFechaGeneracionCodigoTransaccional);
                return RespuestaValidacion;
            }
            
            if (mensajeTransaccional.CtpCodigoConfirmacionValidado)
            {
                //OTP ya utilizado
                RespuestaValidacion = new Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>(EnumEstadosValidacionCodigoTransaccional.CodigoYaValidado, mensajeTransaccional.CtpFechaGeneracionCodigoTransaccional);
                return RespuestaValidacion;
            }

            //Codigo correcto y dentro de los limites
            mensajeTransaccional.CtpCodigoConfirmacionValidado = MarcarComoTerminado;
            mensajeTransaccional.CtpEnviosCodigosTransaccionalesBloqueado = false;
            mensajeTransaccional.CtpIntentosFallidosCodigoTransaccional = 0;
            mensajeTransaccional.CtpCantidadCodigosTransaccionalesEnviados = 0;
            _repositorio.ActualizarDatosCodigoOTP(mensajeTransaccional);

            //Respuesta correcta
            RespuestaValidacion = new Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime>(EnumEstadosValidacionCodigoTransaccional.CodigoCorrecto, mensajeTransaccional.CtpFechaGeneracionCodigoTransaccional);

            return RespuestaValidacion;
        }

        /// <summary>
        /// Método que mapea el objeto CodigoTransaccionalPrepagoPrp
        /// </summary>
        /// <param name="Datos">Método con información del codigo del cliente</param>
        /// <returns></returns>
        private CodigoTransaccionalPrepagoPrp MapearObjetoCodigoTransaccionalPrepagoPrp(DetalleCliente? Datos)
        {
            CodigoTransaccionalPrepagoPrp DatosCoidgoOTP = new();
            if (Datos != null && Datos.IdCodigo != 0)
            {
                DatosCoidgoOTP = new()
                {
                    CtpIdCodigo = Datos.IdCodigo ?? Convert.ToInt64(0),
                    CtpIdPrePagoCliente = Datos.IdPrePagoCliente,
                    CtpCodigoConfirmacionTransaccional = Datos.CodigoConfirmacionTransaccional ?? string.Empty,
                    CtpCodigoConfirmacionValidado = Datos.CodigoConfirmacionValidado ?? false,
                    CtpFechaGeneracionCodigoTransaccional = Datos.FechaGeneracionCodigoTransaccional ?? _utilidades.ObtenerFechaColombia(),
                    CtpEnviosCodigosTransaccionalesBloqueado = Datos.EnviosCodigosTransaccionalesBloqueado ?? false,
                    CtpIntentosFallidosCodigoTransaccional = Datos.IntentosFallidosCodigoTransaccional ?? Convert.ToInt16(0),
                    CtpCantidadCodigosTransaccionalesEnviados = Datos.CantidadCodigosTransaccionalesEnviados ?? Convert.ToInt16(0),
                    CtpIdAplicacion = _utilidades.ObtenerIdAplicacion(),
                    CtpUsuarioCreacion = _utilidades.ObtenerUsuario()
                };
            }
            return DatosCoidgoOTP;
        }

        /// <summary>
        /// Método que mapea el objeto RequestMovimiento
        /// </summary>
        /// <param name="Datos">Método con información del movimiento</param>
        /// <returns></returns>
        private RequestMovimiento? MapearObjetoRequestMovimiento(RequestPagarPrepago Datos)
        {
            RequestMovimiento DatosMovimiento = new()
            {
                TipoDocumento = Datos.TipoDocumento,
                NumeroDocumento = Datos.NumeroDocumento,
                TipoPrepago = Datos.TipoPrepago,
                TipoMovimiento = Datos.TipoMovimiento,
                Valor = Datos.Valor,
                NumeroAprobacion = Datos.NumeroAprobacion,
                IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                Usuario = _utilidades.ObtenerUsuario(),
                DetallePago = Datos.DetallePago
            };

            return DatosMovimiento;
        }

        /// <summary>
        /// Método que mapea el objeto RequestMovimiento
        /// </summary>
        /// <param name="Datos">Método con información del movimiento</param>
        /// <returns></returns>
        private RequestMovimiento? MapearObjetoRequestMovimiento(RequestAnulacion Datos, decimal Valor)
        {
            List<DetallePago>? ItemAnulacion =
            [
                new()
                {
                    T = Datos.NumeroGuia,
                    V = Valor.ToString(),
                }
            ];
            RequestMovimiento DatosMovimiento = new()
            {
                TipoDocumento = Datos.TipoDocumento,
                NumeroDocumento = Datos.NumeroDocumento,
                TipoPrepago = Datos.TipoPrepago,
                TipoMovimiento = EnumTipoMovimiento.DevolucionGuiaAnulada,
                Valor = Valor,
                IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                Usuario = _utilidades.ObtenerUsuario(),
                DetallePago = ItemAnulacion,
            };

            return DatosMovimiento;
        }

        /// <summary>
        /// Método que mapea el objeto RequestMovimiento
        /// </summary>
        /// <param name="Datos">Método con información del moviminetot</param>
        /// <returns></returns>
        public RequestMovimiento MapearObjetoRequestMovimiento(RequestSolicitarTransaccion Datos)
        {
            return new RequestMovimiento()
            {
                TipoDocumento = Datos.TipoDocumento,
                NumeroDocumento = Datos.NumeroDocumento,
                TipoPrepago = Datos.TipoPrepago,
                TipoMovimiento = Datos.TipoMovimiento,
                Valor = Datos.Valor,
                Banco = Datos.NombreBancoTercero,
                TipoCuenta = Datos.NombreTipoCuentaTercero,
                NumeroCuenta = Datos.NumeroCuentaTercero,
                ClienteTransferencia = Datos.NombresTercero,
                DocumentoClienteTransferecia = Datos.NumeroDocumentoTercero,
                IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                Usuario = EnumTipoCuentaBancaria.InterPay.ToString(),
                ReportadoAcajaBanco = Datos.ReportadoCaja
            };
        }

        private RequestMovimiento? MapearObjetoRequestMovimiento(RequestDevolucionPorCambioDeEstado Datos, decimal Valor)
        {
            List<DetallePago>? ItemDevolucion =
            [
                new()
                {
                    T = Datos.NumeroGuia,
                    V = Valor.ToString(),
                }
            ];
            RequestMovimiento DatosMovimiento = new()
            {
                TipoDocumento = Datos.TipoDocumento,
                NumeroDocumento = Datos.NumeroDocumento,
                TipoPrepago = Datos.TipoPrepago,
                TipoMovimiento = EnumTipoMovimiento.DescuentoPorCambioEstado,
                Valor = Valor,
                IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                Usuario = _utilidades.ObtenerUsuario(),
                DetallePago = ItemDevolucion,
            };

            return DatosMovimiento;
        }

        private LogBeneficiarioPrp MapearLogBeneficiario(BeneficiarioPrp datosBeneficiario)
        {
            return new LogBeneficiarioPrp()
            {
                BppIdBeneficiario = datosBeneficiario.BppIdBeneficiario,
                PpcIdPrepagoCliente = datosBeneficiario.PpcIdPrepagoCliente,
                TdppIdTipoDocumento = datosBeneficiario.TdppIdTipoDocumento,
                LbpPrimerNombre = datosBeneficiario.BppPrimerNombre,
                LbpSegundoNombre = datosBeneficiario.BppSegundoNombre,
                LbpPrimerApellido = datosBeneficiario.BppPrimerApellido,
                LbpSegundoApellido = datosBeneficiario.BppSegundoApellido,
                LbpNumeroDocumento = datosBeneficiario.BppNumeroDocumento,
                LbpNumeroCuentaBancaria = datosBeneficiario.BppNumeroCuentaBancaria,
                BppCodigoEntidad = datosBeneficiario.BppCodigoEntidad,
                TbcIdTipoCuentaBancaria = datosBeneficiario.IdTipoCuentaBancaria,
                LbpUsuarioCreacion = datosBeneficiario.BppUsuarioCreacion,
                LbpFechaCreacion = datosBeneficiario.BppFechaCreacion,
                LbpUsuarioModificacion = datosBeneficiario.BppUsuarioModificacion,
                LbpFechaModificacion = datosBeneficiario.BppFechaModificacion,
                LbpFechaUltimaTransferencia = datosBeneficiario.BppFechaUltimaTransferencia,
                LbpFechaLog = _utilidades.ObtenerFechaColombia()
            };
        }

        #region Mensajeria
        /// <summary>
        /// Método que permite realizar el envío de mensjaes por sms o correo 
        /// </summary>
        /// <param name="TipoEnvio">Tipo de envio sms o correo</param>
        /// <param name="tiempoExpiracionCodTrans"></param>
        /// <param name="Insertar"></param>
        /// <param name="DatosCodigo"></param>
        /// <param name="enumCanalEnvio"></param>
        /// <param name="DatosCuentaPrepago"></param>
        /// <param name="tipoMensaje"></param>
        /// <returns></returns>
        private async Task<CodigoTransaccionalPrepagoPrp> GenerarMensajeria(EnumCanalEnvioMensajeTransaccional TipoEnvio, int tiempoExpiracionCodTrans,
            bool Insertar, CodigoTransaccionalPrepagoPrp DatosCodigo, EnumCanalEnvioMensajeTransaccional enumCanalEnvio, DetalleCliente? DatosCuentaPrepago, EnumTipoProcesoEnvio? tipoMensaje = null)
        {
            ArgumentNullException.ThrowIfNull(DatosCuentaPrepago);

            CodigoTransaccionalPrepagoPrp codigoPersistido = GenerarYCargarCodigo(Insertar, DatosCodigo, DatosCuentaPrepago);

            string tipoMensajeParametrico = ObtenerClavePlantilla(tipoMensaje, TipoEnvio);
            string mensajeParametrico = ObtenerParametrosRepositorio(tipoMensajeParametrico);
            if (string.IsNullOrEmpty(mensajeParametrico)) return codigoPersistido;

            RespuestaGeneral<List<ResponseMensajesNotificacion>>? respuestaDatosCorreo = await _torreNotificacionService.ConsultarDatosCorreoTransacciones();
            if (respuestaDatosCorreo == null || respuestaDatosCorreo.Error || respuestaDatosCorreo.Resultado == null)
                return codigoPersistido;

            bool esSms = enumCanalEnvio == EnumCanalEnvioMensajeTransaccional.Sms;
            string? nombreMensaje = ResolverNombreMensaje(esSms);
            if (string.IsNullOrEmpty(nombreMensaje)) return codigoPersistido;

            ResponseMensajesNotificacion datosNotificacionCorreo = respuestaDatosCorreo.Resultado.First(x => x.MSN_NombreMensajeSolicitud == nombreMensaje);
            if (datosNotificacionCorreo == null) return codigoPersistido;

            int tiempoEnMinutos = Math.Max(1, tiempoExpiracionCodTrans / 60);

            try
            {
                string mensajeFormateado = esSms
                    ? codigoPersistido.CtpCodigoConfirmacionTransaccional
                    : string.Format(mensajeParametrico, DatosCuentaPrepago.PrimerNombre, codigoPersistido.CtpCodigoConfirmacionTransaccional, tiempoEnMinutos);

                RequestDatosNotificacionUsuario request = ConstruirRequest(DatosCuentaPrepago, mensajeFormateado, datosNotificacionCorreo, esSms);

                await _torreNotificacionService.EnviarNotificacionIndividual(request, esSms);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enviando mensaje transaccional: {ex.Message}");
                throw;
            }

            return codigoPersistido;
        }

        private RequestDatosNotificacionUsuario ConstruirRequest(DetalleCliente cuenta, string mensajeListo, ResponseMensajesNotificacion datos, bool esSms)
        {
            int idAplicacion = Convert.ToInt32(_configuration.GetRequiredSection("IdAplicacionNotificacion").Value);

            return new RequestDatosNotificacionUsuario
            {
                Celular = esSms ? cuenta.NumeroCelular : null,
                Correo = esSms ? null : cuenta.CorreoElectronico,
                NombreUsuario = cuenta.PrimerNombre,
                IdAplicacion = idAplicacion,
                IdProceso = datos.PRO_IDProceso,
                IdMensaje = datos.MSN_IdMensajeSolicitud,
                Parametros = [mensajeListo]
            };
        }

        private CodigoTransaccionalPrepagoPrp GenerarYCargarCodigo(bool insertar, CodigoTransaccionalPrepagoPrp datosCodigo, DetalleCliente datosCuentaPrepago)
        {
            int codigoTransaccional = GenerarToken();

            if (insertar)
            {
                datosCodigo = new CodigoTransaccionalPrepagoPrp()
                {
                    CtpCodigoConfirmacionTransaccional = codigoTransaccional.ToString(),
                    CtpCodigoConfirmacionValidado = false,
                    CtpFechaGeneracionCodigoTransaccional = _utilidades.ObtenerFechaColombia(),
                    CtpEnviosCodigosTransaccionalesBloqueado = false,
                    CtpIntentosFallidosCodigoTransaccional = 0,
                    CtpCantidadCodigosTransaccionalesEnviados = 1,
                    CtpIdPrePagoCliente = datosCuentaPrepago is null ? 0 : datosCuentaPrepago.IdPrePagoCliente,
                    CtpUsuarioCreacion = _utilidades.ObtenerUsuario(),
                    CtpIdAplicacion = _utilidades.ObtenerIdAplicacion()
                };
                _repositorio.InsertarCodigoOTP(datosCodigo);
            }
            else
            {
                datosCodigo.CtpCodigoConfirmacionTransaccional = codigoTransaccional.ToString();
                datosCodigo.CtpCodigoConfirmacionValidado = false;
                datosCodigo.CtpFechaGeneracionCodigoTransaccional = _utilidades.ObtenerFechaColombia();
                datosCodigo.CtpEnviosCodigosTransaccionalesBloqueado = false;
                datosCodigo.CtpIntentosFallidosCodigoTransaccional = 0;
                datosCodigo.CtpCantidadCodigosTransaccionalesEnviados += 1;
                _repositorio.ActualizarDatosCodigoOTP(datosCodigo);
            }

            return datosCodigo;
        }

        private string ObtenerClavePlantilla(EnumTipoProcesoEnvio? tipoMensaje, EnumCanalEnvioMensajeTransaccional tipoEnvio)
        {
            return tipoMensaje switch
            {
                EnumTipoProcesoEnvio.CrearBeneficiario => tipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms ? "inscribirTerceroPrepagoSms" : "inscribirTerceroPrepagoEmail",
                EnumTipoProcesoEnvio.InactivarBeneficiario => tipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms ? "eliminarTerceroPrepagoSms" : "eliminarTerceroPrepagoEmail",
                EnumTipoProcesoEnvio.GenerarTransferencia => tipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms ? "GenerarTransferenciaPrepagoSms" : "GenerarTransferenciaPrepagoEmail",
                EnumTipoProcesoEnvio.ActivarCuentaInterPay => tipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms ? "ActivarCuentaInterPaySms" : "ActivarCuentaInterPayEmail",
                _ => tipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms ? "mensajePagoPrepagoSms" : "mensajePagoPrepagoEmail",
            };
        }

        private static string? ResolverNombreMensaje(bool esSms)
        {
            string? nombre;
            if (esSms)
                DicNotificaciones.Mensajes.TryGetValue(EnumNotificaciones.SeguridadInterPaySms, out nombre);
            else
                DicNotificaciones.Mensajes.TryGetValue(EnumNotificaciones.SeguridadInterPayEmail, out nombre);
            return nombre;
        }

        /// <summary>
        /// Método que permite realizar
        /// </summary>
        /// <param name="TipoEnvio">Envío por SMS o correo</param>
        /// <param name="correoOCelular">dirección destino</param>
        /// <param name="ValorPago">Valor Pago</param>
        /// <param name="NombreCliente">Nombre del cliente</param>
        private async void GenerarMensajeConfirmacionPagoPrepago(EnumCanalEnvioMensajeTransaccional TipoEnvio, string? correoOCelular, decimal ValorPago, string? NombreCliente)
        {
            if (TipoEnvio == EnumCanalEnvioMensajeTransaccional.Sms)
            {
                string mensajeParametrico = ObtenerParametrosRepositorio("mensajePagoCorrectoPrepagoSms");
                string mensajeFinal = string.Format(mensajeParametrico, $"${ValorPago:#,###}");
                await _utilidades.EnvioSmsAWSAsync(mensajeFinal, correoOCelular);
            }
            else
            {
                string mensajeParametrico = ObtenerParametrosRepositorio("mensajePagoCorrectoPrepagoMail");
                string mensajeFinal = string.Format(mensajeParametrico, NombreCliente, $"${ValorPago:#,###}");
                await _utilidades.EnvioEmailAWSAsync(mensajeFinal, "Aprobación pago Inter Pay Inter Rapidísimo", correoOCelular);
            }
        }

        /// <summary>
        /// Se extraen los parámetros desde el repositorio de datos primero valida si existe en cache 
        /// </summary>
        /// <param name="llave"></param>
        /// <returns></returns>
        private string ObtenerParametrosRepositorio(string llave)
        {
            Task<string?> solicitudParametroFrameword(string key) => Task.FromResult(_repositorio.ConsultaParametro(key));
            string token = _transferenciaCache.GetOrCreateCachedValueAsync<string?>(llave, solicitudParametroFrameword).Result ?? "";
            return token;
        }
        #endregion

        /// <summary>
        /// Generacion de token
        /// </summary>
        /// <returns></returns>
        private static int GenerarToken()
        {
            // Rango mínimo y máximo
            int min = 100000;
            int max = 999999;

            // Calcula el rango de valores posibles
            int range = max - min + 1;

            // Crea un array de bytes para almacenar el valor
            byte[] data = new byte[4];

            // Genera bytes criptográficamente seguros
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(data);
            }

            // Convierte los bytes en un entero de 32 bits
            int randomValue = BitConverter.ToInt32(data, 0) & 0x7FFFFFFF;

            // Mapea el valor aleatorio al rango deseado y devuelve el resultado
            return min + (randomValue % range);
        }

        /// <summary>
        /// Consulta el api que se conecta al servicio de credibanco y cancela el estado del código QR
        /// </summary>
        /// <param name="DatosConsultaCodigoQR"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseCancelarQR>?> CancelarApiCredibanco(long IdGeneracionCodigoQR)
        {
            RespuestaGeneral<ResponseCancelarQR>? Respuesta;
            string ApiUrl = _configuration.GetRequiredSection("UrlApiMediosPagoCloud").Value + "api/Credibanco/CancelarQR";
            Respuesta = await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseCancelarQR>?>(
                HttpMethod.Post,
                ApiUrl,
                parameters: new Dictionary<string, string> { { "IdCodigoQR", IdGeneracionCodigoQR.ToString() } }
                );
            return Respuesta;
        }

        #endregion

        public RespuestaGeneral<long> CrearBeneficiario(RequestBeneficiario Beneficiario)
        {
            RespuestaGeneral<long> Respuesta = new();

            long IdCuentaPrepago = _repositorio.ConsultarIdCuentaPrepago(Beneficiario.TipoDocumento.ToString(), Beneficiario.NumeroDocumento, (short)Beneficiario.TipoPrepago);
            if (IdCuentaPrepago == 0)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontró la cuenta prepago asociada al cliente";
                Respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return Respuesta;
            }

            DetalleCliente? DatosClienteCodigoOTP = _repositorio.ConsultarCuentaPrepago(Beneficiario.TipoDocumento.ToString(), Beneficiario.NumeroDocumento, (short)Beneficiario.TipoPrepago, (short)EnumEstadoPrepago.Activo);

            Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime> respuestaValidacionCodigo = ValidacionCodigoTransaccional(DatosClienteCodigoOTP, Beneficiario.CodigoOtp.ToString(), false);

            switch (respuestaValidacionCodigo.Item1)
            {
                case EnumEstadosValidacionCodigoTransaccional.CodigoIncorrecto:
                case EnumEstadosValidacionCodigoTransaccional.TiempoExpiradoDelCodigo:
                case EnumEstadosValidacionCodigoTransaccional.MaximoIntentosFallidosPermitidos:
                    Respuesta.Error = true;
                    Respuesta.Mensaje = $"Error en la validación del código OTP, error: {respuestaValidacionCodigo.Item1}";
                    break;
                case EnumEstadosValidacionCodigoTransaccional.CodigoCorrecto:

                    BeneficiarioPrp DataRequest = new()
                    {
                        PpcIdPrepagoCliente = IdCuentaPrepago,
                        TdppIdTipoDocumento = Beneficiario.IdTipoDocumentoBeneficiario.ToString(),
                        BppPrimerNombre = Beneficiario.PrimerNombre,
                        BppSegundoNombre = Beneficiario.SegundoNombre,
                        BppPrimerApellido = Beneficiario.PrimerApellido,
                        BppSegundoApellido = Beneficiario.SegundoApellido,
                        BppNumeroDocumento = Beneficiario.NumeroDocumentoBeneficiario,
                        BppNumeroCuentaBancaria = Beneficiario.NumeroCuentaBancaria,
                        BppCodigoEntidad = Beneficiario.CodigoEntidad,
                        IdTipoCuentaBancaria = (sbyte)Beneficiario.IdTipoCuentaBancaria,
                        BppUsuarioCreacion = _utilidades.ObtenerUsuario(),
                        BppFechaCreacion = _utilidades.ObtenerFechaColombia(),
                        BppEstado = 1 //Activo
                    };

                    BeneficiarioPrp? ValidarBeneficiario = _repositorio.ConsultarBeneficiarioExistente(
                        IdCuentaPrepago, 
                        Beneficiario.IdTipoDocumentoBeneficiario, 
                        Beneficiario.NumeroDocumentoBeneficiario,
                        (sbyte)Beneficiario.IdTipoCuentaBancaria, 
                        Beneficiario.CodigoEntidad,
                        Beneficiario.NumeroCuentaBancaria
                    );

                    long IdBeneficiario = (ValidarBeneficiario != null ) ? ValidarBeneficiario.BppIdBeneficiario : _repositorio.CrearBeneficiario(DataRequest);

                    Respuesta.Resultado = IdBeneficiario;
                    Respuesta.StatusCode = (int)HttpStatusCode.OK;
                    Respuesta.Mensaje = "Beneficiario creado correctamente";
                    Respuesta.Descripcion = "Beneficiario creado correctamente";

                    break;
                default:
                    break;
            }
            return Respuesta;
        }
        public RespuestaGeneral<long> EditarBeneficiario(RequestBeneficiario beneficiario)
        {
            RespuestaGeneral<long> respuesta = new(); 

            RespuestaGeneral<BeneficiarioPrp> validacion = ValidarBeneficiario(beneficiario);
            if (validacion.Resultado == null)
            {
                respuesta.Error = true;
                respuesta.StatusCode = validacion.StatusCode;
                respuesta.Mensaje = validacion.Mensaje;
                return respuesta;
            }

            BeneficiarioPrp datosBeneficiario = validacion.Resultado;
            LogBeneficiarioPrp registroLog = MapearLogBeneficiario(datosBeneficiario);

            datosBeneficiario.TdppIdTipoDocumento = beneficiario.IdTipoDocumentoBeneficiario.ToString();
            datosBeneficiario.BppPrimerNombre = beneficiario.PrimerNombre;
            datosBeneficiario.BppSegundoNombre = beneficiario.SegundoNombre;
            datosBeneficiario.BppPrimerApellido = beneficiario.PrimerApellido;
            datosBeneficiario.BppSegundoApellido = beneficiario.SegundoApellido;
            datosBeneficiario.BppNumeroDocumento = beneficiario.NumeroDocumentoBeneficiario;
            datosBeneficiario.BppNumeroCuentaBancaria = beneficiario.NumeroCuentaBancaria;
            datosBeneficiario.BppCodigoEntidad = beneficiario.CodigoEntidad;
            datosBeneficiario.IdTipoCuentaBancaria = (sbyte)beneficiario.IdTipoCuentaBancaria;
            datosBeneficiario.BppUsuarioModificacion = _utilidades.ObtenerUsuario();
            datosBeneficiario.BppFechaModificacion = _utilidades.ObtenerFechaColombia();

            _repositorio.ActualizarBeneficiario(datosBeneficiario, registroLog);

            respuesta.Resultado = datosBeneficiario.BppIdBeneficiario;
            respuesta.StatusCode = (int)HttpStatusCode.OK;
            respuesta.Mensaje = "Beneficiario actualizado correctamente";
            return respuesta;
           
        }

        private RespuestaGeneral<BeneficiarioPrp> ValidarBeneficiario(RequestBeneficiario beneficiario)
        {
            RespuestaGeneral<BeneficiarioPrp> respuesta = new();

            if (beneficiario.IdBeneficiario == 0)
            {
                respuesta.Mensaje = "El id beneficiario es requerido";
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return respuesta;
            }
            DetalleCliente? DatosCliente = _repositorio.ConsultarCuentaPrepago(beneficiario.TipoDocumento.ToString(), beneficiario.NumeroDocumento, (short)beneficiario.TipoPrepago, (short)EnumEstadoPrepago.Activo);
            if (DatosCliente == null)
            {
                respuesta.Mensaje = "No se encontró la cuenta prepago asociada al cliente";
                respuesta.StatusCode = (int)HttpStatusCode.NotFound;
                return respuesta;
            }
            
            BeneficiarioPrp? datosBeneficiario = _repositorio.ConsultarBeneficiarioPorId(beneficiario.IdBeneficiario!.Value);
            if (datosBeneficiario == null)
            {
                respuesta.Mensaje = "No se encontró el beneficiario a editar";
                respuesta.StatusCode = (int)HttpStatusCode.NotFound;
                return respuesta;
            }

            if (datosBeneficiario!.PpcIdPrepagoCliente != DatosCliente!.IdPrePagoCliente)
            {
                respuesta.Mensaje = "El beneficiario no pertenece a la cuenta del cliente indicado";
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return respuesta;
            }
            if (datosBeneficiario.IdTipoCuentaBancaria == 4)
            {
                respuesta.Mensaje = "No es posible modificar un beneficiario con cuenta Inter Pay";
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return respuesta;
            }
            else
            {
                respuesta.Resultado = datosBeneficiario;
                return respuesta;
            }
        }

        public RespuestaGeneral<List<ResponseBeneficiario>> ConsultarBeneficiarios(RequestUsuarioInterPay requestUsuarioInterPay)
        {
            RespuestaGeneral<List<ResponseBeneficiario>> Respuesta = new();
            if (string.IsNullOrEmpty(requestUsuarioInterPay.TipoDocumento.ToString()) || string.IsNullOrEmpty(requestUsuarioInterPay.NumeroDocumento))
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontraron datos para ingresar al modelo";
                Respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return Respuesta;
            }

            List<BeneficiarioPrp> ListaBeneficiarios = _repositorio.ListarBeneficiarios(requestUsuarioInterPay);
            if (ListaBeneficiarios == null || ListaBeneficiarios.Count == 0)
            {
                Respuesta.Resultado = [];
                Respuesta.Mensaje = "No se encontraron beneficiarios asociados al cliente";
                Respuesta.StatusCode = (int)HttpStatusCode.NotFound;
                return Respuesta;
            }

            List<ResponseBeneficiario> ListaResponseBeneficiarios = [.. ListaBeneficiarios.Select(x=> new ResponseBeneficiario()
            {
                IdBeneficiario = x.BppIdBeneficiario,
                IdCuentaPrepago = x.PpcIdPrepagoCliente,
                IdTipoDocumento = x.TdppIdTipoDocumento,
                PrimerNombre = x.BppPrimerNombre,
                SegundoNombre = x.BppSegundoNombre,
                PrimerApellido = x.BppPrimerApellido,
                SegundoApellido = x.BppSegundoApellido,
                NumeroDocumento = x.BppNumeroDocumento,
                NumeroCuentaBancaria = _utilidades.DesencriptarCuentaBancaria(x.BppNumeroCuentaBancaria),
                MascaraNumeroCuentaBancaria = _utilidades.DesencriptarCuentaBancaria(x.BppNumeroCuentaBancaria),
                CodigoEntidad = x.BppCodigoEntidad,
                NombreEntidad = x.BppCodigoEntidadNavigation.EntNombreEntidad,
                IdTipoCuentaBancaria = x.IdTipoCuentaBancaria,
                TipoCuentaBancaria = x.IdTipoCuentaBancariaNavigation.TcbNombreTipoCuenta,
                Estado = x.BppEstado,
                UsuarioCreacion = x.BppUsuarioCreacion,
                FechaCreacion = x.BppFechaCreacion,
                UsuarioModificacion = x.BppUsuarioModificacion,
                FechaModificacion = x.BppFechaModificacion
            })];

            // Enmascarar el número de cuenta bancaria
            foreach (var item in ListaResponseBeneficiarios)
            {
                item.MascaraNumeroCuentaBancaria = string.IsNullOrWhiteSpace(item.MascaraNumeroCuentaBancaria) ? "" : $"****{item.MascaraNumeroCuentaBancaria.Substring(item.MascaraNumeroCuentaBancaria.Length - 4, 4)}";
            }

            Respuesta.Resultado = ListaResponseBeneficiarios;
            Respuesta.StatusCode = (int)HttpStatusCode.OK;
            Respuesta.Mensaje = "Consulta de beneficiarios exitosa";
            Respuesta.Descripcion = "Consulta de beneficiarios exitosa";
            return Respuesta;
        }

        public RespuestaGeneral<bool> InactivarBeneficiario(RequestInactivarBeneficiario requestBeneficiario)
        {
            RespuestaGeneral<bool> Respuesta = new();

            DetalleCliente? DatosCliente = _repositorio.ConsultarCuentaPrepago(requestBeneficiario.TipoDocumento.ToString(), requestBeneficiario.NumeroDocumento, (short)requestBeneficiario.TipoPrepago, (short)EnumEstadoPrepago.Activo);

            if (DatosCliente == null)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontró la cuenta prepago asociada al cliente";
                Respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return Respuesta;
            }

            BeneficiarioPrp? DatosBeneficiario = _repositorio.ConsultarBeneficiarioPorId(requestBeneficiario.IdBeneficiario);
            if (DatosBeneficiario == null)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "No se encontró el beneficiario a eliminar";
                Respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return Respuesta;
            }
            if (DatosCliente.IdPrePagoCliente != DatosBeneficiario.PpcIdPrepagoCliente )
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "El beneficiario no pertenece al cliente indicado";
                Respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return Respuesta;
            }

            _repositorio.InactivarBeneficiario(requestBeneficiario.IdBeneficiario, _utilidades.ObtenerUsuario());
            Respuesta.Resultado = true;
            Respuesta.StatusCode = (int)HttpStatusCode.OK;
            Respuesta.Mensaje = "Beneficiario eliminado correctamente";
            Respuesta.Descripcion = "Beneficiario eliminado correctamente";

            return Respuesta;
        }
        public RespuestaGeneral<bool> DatosTransferenciaCorrectos(RequestSolicitarTransaccion DatosTransferencia)
        {
            RespuestaGeneral<bool> Respuesta = new();

            DetalleCliente? DatosClienteCodigoOTP = _repositorio.ConsultarCuentaPrepago(DatosTransferencia.TipoDocumento.ToString(), DatosTransferencia.NumeroDocumento, (short)DatosTransferencia.TipoPrepago, (short)EnumEstadoPrepago.Activo);

            Tuple<EnumEstadosValidacionCodigoTransaccional, DateTime> respuestaValidacionCodigo = ValidacionCodigoTransaccional(DatosClienteCodigoOTP, DatosTransferencia.CodigoOtp, true);

            switch (respuestaValidacionCodigo.Item1)
            {
                case EnumEstadosValidacionCodigoTransaccional.CodigoIncorrecto:
                case EnumEstadosValidacionCodigoTransaccional.TiempoExpiradoDelCodigo:
                case EnumEstadosValidacionCodigoTransaccional.MaximoIntentosFallidosPermitidos:
                case EnumEstadosValidacionCodigoTransaccional.CodigoYaValidado:
                    Respuesta.Error = true;
                    Respuesta.Mensaje = $"Error en la validación del código OTP, error: {respuestaValidacionCodigo.Item1}";
                    break;
                case EnumEstadosValidacionCodigoTransaccional.CodigoCorrecto:
                    Respuesta.Resultado = true;
                    Respuesta.StatusCode = (int)HttpStatusCode.OK;
                    Respuesta.Mensaje = "Código validado correctamente";
                    Respuesta.Descripcion = "Código validado correctamente";
                    break;
                default:
                    break;
            }

            return Respuesta;
        }
        #region TransferenciaEntreInterPay          
        public RespuestaGeneral<long> TranferenciaEntreInterPay(RequestSolicitarTransaccion? datosMovimiento)
        {
            RespuestaGeneral<long> respuesta = new();
            if (datosMovimiento == null)
            {
                respuesta.Error = true;
                respuesta.Mensaje = "No se encontraron datos para procesar la transferencia";
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                return respuesta;
            }

            ClientePrp? dataCliente = _repositorio.ConsultarCliente(datosMovimiento.TipoDocumento.ToString(), datosMovimiento.NumeroDocumento);
            BeneficiarioPrp? dataBeneficiario = _repositorio.ConsultarBeneficiarioPorId(datosMovimiento.IdCuentabancaria);
            DetalleCliente? dataClienteBeneficiario = _repositorio.ConsultarClientePorIdBolsillo(dataBeneficiario!.BppNumeroCuentaBancaria);

            string validarDatosMensaje = ValidarDatosMovimiento(datosMovimiento, dataBeneficiario, dataCliente, dataClienteBeneficiario);
            if (!string.IsNullOrEmpty(validarDatosMensaje))
            {
                respuesta.Error = true;
                respuesta.Mensaje = $"Error al procesar la transferencia: {validarDatosMensaje}";
                respuesta.StatusCode = (int)HttpStatusCode.NotFound;
                return respuesta;
            }

            RespuestaGeneral<long> resultadoOrigen = CrearMovimientoOrigen(datosMovimiento, dataBeneficiario);
            if (resultadoOrigen.Error)
            {
                return resultadoOrigen;
            }

            RespuestaGeneral<long> resultadoDestino = CrearMovimientoDestino(datosMovimiento, dataClienteBeneficiario!, dataCliente!, resultadoOrigen.Resultado);
            if (resultadoDestino.Error)
            {
                return resultadoDestino;
            }

            _repositorio.ActualizarUltimaFechaTransferenciaBeneficiario(dataBeneficiario.BppIdBeneficiario);

            respuesta.Resultado = resultadoOrigen.Resultado; 
            respuesta.Mensaje = "Transferencia realizada exitosamente";
            respuesta.StatusCode = (int)HttpStatusCode.OK;
            return respuesta;

        }
        private string ValidarDatosMovimiento(RequestSolicitarTransaccion? datosMovimiento, BeneficiarioPrp? dataBeneficiario, ClientePrp? dataCliente, DetalleCliente? dataClienteBeneficiario)
        {
            // 1. Validar el cliente origen (evita el NullReferenceException después)
            if (dataCliente == null)
            {
                return "No se encontró información del cliente origen";
            }

            // 2. Validar cuenta prepago
            long idCuentaPrepago = _repositorio.ConsultarIdCuentaPrepago(datosMovimiento!.TipoDocumento.ToString(), datosMovimiento.NumeroDocumento, (short)EnumTipoPrepago.PortalClientes);
            if (idCuentaPrepago == 0)
            {
                return "No se encontró información relacionada con la cuenta del cliente";
            }

            // 3. Validar beneficiarios
            if (dataBeneficiario == null)
            {
                return "No se encontró información relacionada con el beneficiario";
            }

            if (dataClienteBeneficiario == null)
            {
                return "No se encontró información relacionada con el beneficiario como cliente InterPay";
            }

            return string.Empty;
        }
        private RespuestaGeneral<long> CrearMovimientoOrigen(RequestSolicitarTransaccion datosMovimiento, BeneficiarioPrp beneficiario)
        {
            RespuestaGeneral<long> respuesta = new();

            string nombreCompletoBeneficiario = string.Join(" ", new[]
            {
                beneficiario.BppPrimerNombre, 
                beneficiario.BppSegundoNombre, 
                beneficiario.BppPrimerApellido, 
                beneficiario.BppSegundoApellido
            }.Where(n => !string.IsNullOrWhiteSpace(n)));

            RequestMovimiento movimientoOrigen = new()
            {
                TipoDocumento = datosMovimiento.TipoDocumento,
                NumeroDocumento = datosMovimiento.NumeroDocumento,
                TipoPrepago = datosMovimiento.TipoPrepago,
                TipoMovimiento = datosMovimiento.TipoMovimiento,
                Valor = datosMovimiento.Valor,
                Usuario = EnumTipoCuentaBancaria.InterPay.ToString(),
                IdAplicacion = datosMovimiento.IdAplicacion > 0 ? datosMovimiento.IdAplicacion : _utilidades.ObtenerIdAplicacion(),
                ClienteTransferencia = nombreCompletoBeneficiario,
                DocumentoClienteTransferecia = beneficiario.BppNumeroDocumento,
                NumeroCuenta = beneficiario.BppNumeroCuentaBancaria,
                Banco = datosMovimiento.NombreBancoTercero,
                TipoCuenta = EnumTipoCuentaBancaria.InterPay.ToString()
            };

            RespuestaGeneral<long> resultadoOrigen = GenerarMovimiento(movimientoOrigen);
            if (resultadoOrigen.Error)
            {
                respuesta.Error = true;
                respuesta.Mensaje = $"Error al generar movimiento de origen: {resultadoOrigen.Mensaje}";
                respuesta.StatusCode = (int)HttpStatusCode.InternalServerError;
                return respuesta;
            }
            _repositorio.IngresarNumeroAprobacion(resultadoOrigen.Resultado);

            respuesta.Resultado = resultadoOrigen.Resultado;
            return respuesta;
        }

        private RespuestaGeneral<long> CrearMovimientoDestino(RequestSolicitarTransaccion datosMovimiento, DetalleCliente dataClienteBeneficiario, ClientePrp dataCliente, long numeroAprobacion)
        {
            RespuestaGeneral<long> respuesta = new();
            string nombreCompletoOrigen = string.Join(" ", new[]
            {
                dataCliente.CppPrimerNombre,
                dataCliente.CppSegundoNombre,
                dataCliente.CppPrimerApellido,
                dataCliente.CppSegundoApellido
            }.Where(n => !string.IsNullOrWhiteSpace(n)));

            string cuentaOrigen = dataCliente.PrepagoClientePrps.FirstOrDefault()?.PpcIuc ?? string.Empty;

            RequestMovimiento movimientoDestino = new()
            {
                TipoDocumento = (EnumTipoDocumento)Enum.Parse(typeof(EnumTipoDocumento), dataClienteBeneficiario.TipoDocumento, true),
                NumeroDocumento = dataClienteBeneficiario.NumeroDocumento,
                TipoPrepago = (EnumTipoPrepago)Enum.Parse(typeof(EnumTipoPrepago), dataClienteBeneficiario.IdTipoPrepago.ToString(), true),
                TipoMovimiento = EnumTipoMovimiento.DepósitoTransferenciaInterPay,
                Valor = datosMovimiento.Valor,
                Usuario = EnumTipoCuentaBancaria.InterPay.ToString(),
                IdAplicacion = datosMovimiento.IdAplicacion > 0 ? datosMovimiento.IdAplicacion : _utilidades.ObtenerIdAplicacion(),
                ClienteTransferencia = nombreCompletoOrigen,
                DocumentoClienteTransferecia = dataCliente.CppNumeroDocumento,
                NumeroCuenta = cuentaOrigen,
                NumeroAprobacion = numeroAprobacion.ToString()
            };

            RespuestaGeneral<long> resultadoDestino = GenerarMovimiento(movimientoDestino);
            if (resultadoDestino.Error)
            {
                respuesta.Error = true;
                respuesta.Mensaje = $"Error al generar movimiento de destino: {resultadoDestino.Mensaje}";
                respuesta.StatusCode = (int)HttpStatusCode.InternalServerError;
                return respuesta;
            }
                
            respuesta.Descripcion = numeroAprobacion.ToString();
            return respuesta; 
        }

        public RespuestaGeneral<List<ResponseBeneficiario>> ConsultarClientePorIdBolsillo(string idBolsillo)
        {
            RespuestaGeneral<List<ResponseBeneficiario>> respuesta = new();

            if (string.IsNullOrWhiteSpace(idBolsillo))
            {   
                respuesta.Error = true;
                respuesta.Mensaje = "El número del bolsillo no puede ser nulo o vacío";
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                respuesta.Resultado = [];
                return respuesta;  
            }

            DetalleCliente? cliente = _repositorio.ConsultarClientePorIdBolsillo(idBolsillo);
            if (cliente == null)
            {
                respuesta.Error = true;
                respuesta.Mensaje = "No se encontró información del cliente para el bolsillo proporcionado";
                respuesta.StatusCode = (int)HttpStatusCode.NotFound;
                respuesta.Resultado = [];
                return respuesta;
            }
                
            List<ResponseBeneficiario> listaResultados = cliente != null
               ? [
                  new ResponseBeneficiario
                  {
                    IdCuentaPrepago = cliente.IdPrePagoCliente,
                    NumeroDocumento = cliente.NumeroDocumento,
                    IdTipoDocumento = cliente.TipoDocumento,
                    PrimerNombre = cliente.PrimerNombre,
                    SegundoNombre = cliente.SegundoNombre,
                    PrimerApellido = cliente.PrimerApellido,
                    SegundoApellido = cliente.SegundoApellido,
                    NumeroCuentaBancaria = idBolsillo,
                    MascaraNumeroCuentaBancaria = idBolsillo.Length >= 4
                        ? $"****{idBolsillo.Substring(idBolsillo.Length - 4, 4)}"
                        : idBolsillo,
                    CodigoEntidad = ((short)EnumEntidad.InterPay).ToString(),
                    NombreEntidad = EnumEntidad.InterPay.ToString() ,
                    IdTipoCuentaBancaria = (sbyte)EnumTipoCuentaBancaria.InterPay,
                    TipoCuentaBancaria = EnumTipoCuentaBancaria.InterPay.ToString()
                  }
                ]: [];
              
            respuesta.Resultado = listaResultados;
            respuesta.StatusCode = (int)HttpStatusCode.OK;
            respuesta.Mensaje = "Consulta exitosa";
            return respuesta;
        }
    }
    #endregion
}