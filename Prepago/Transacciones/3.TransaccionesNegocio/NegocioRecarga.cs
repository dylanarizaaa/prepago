using _2.TransaccionesContratosDatos.ModelosPrepago;
using _3.TransaccionesNegocio.Interface;
using _3.TransaccionesNegocio.Negocio.Interface;
using _4.TransaccionesDatos.Datos.Interface;
using _4.TransaccionesDatos.Interface;
using _6.TransaccionesTransversal.Entidades;
using _6.TransaccionesTransversal.Entidades.Payzen;
using _6.TransaccionesTransversal.Enumerables;
using _6.TransaccionesTransversal.Interface;
using _6.TransaccionesTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text.Json;

namespace _3.TransaccionesNegocio
{
    public class NegocioRecarga(IConfiguration _configuration, IIntegraciones _integraciones, IRepositorio _repositorio, IRepositorioRecarga _repositorioRecarga,IUtilidades _utilidades,INegocio _negocio) : INegocioRecarga
    {
        #region CodigoQR
        /// <summary>
        /// Método que se conecta al servicio de credibanco y genera código QR
        /// </summary>
        /// <param name="DatosCodigo"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseGeneracionQR>?> GenerarCodigoQRRecarga(RequestGeneracionQR DatosCodigo)
        {
            RespuestaGeneral<ResponseGeneracionQR> Respuesta = new();
            try
            {

                RequestGeneracionQRCredibanco DatosQRCredibanco = new()
                {
                    IdBanco = DatosCodigo.IdBanco,
                    Total = DatosCodigo.Total,
                    Origen = new ConceptoOrigen()
                    {
                        CodidoUnico = _repositorio.ConsultaParametro("CodigoUnicoPrepagoRecargaQR"),
                        OrigenSolicitud = _repositorio.ConsultaParametro("LLaveOrigenSolicitudRecargaQR")
                    }
                };

                string ApiUrl = _configuration.GetRequiredSection("UrlApiMediosPagoCloud").Value + "api/Credibanco/GenerarQR";


                Respuesta = await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseGeneracionQR>?>(
                    HttpMethod.Post,
                    ApiUrl,
                    content: DatosQRCredibanco);


                RecargaCodigoQrPrp DatosCodigoQR = new()
                {
                    RcpIdPrePagoCliente = _repositorio.ConsultarIdCuentaPrepago(DatosCodigo.TipoDocumento.ToString(), DatosCodigo.NumeroDocumento, (short)DatosCodigo.TipoPrepago),
                    RcpIdMovimiento = 0,
                    RcpIdGeneracionCodigosQr = Respuesta?.Resultado?.IdGeneracionCodigoQR ?? 0,
                    RcpEstado = (short)EnumEstadoCodigoQR.EnProceso,
                    RcpEntidadMedioPago = DatosCodigo.IdBanco.ToString(),
                    RcpValor = DatosCodigo.Total,
                    RcpFecha = _utilidades.ObtenerFechaColombia()
                };

                _repositorioRecarga.InsertarRegistroCodigoQR(DatosCodigoQR);

                if (Respuesta != null && Respuesta.Resultado != null)
                {
                    string? TExpiracion = _repositorio.ConsultaParametro("TiempoExpiracionCodigoQR");
                    string? IConsulta = _repositorio.ConsultaParametro("TiempoIntervaloConsultaCodigoQR");

                    Respuesta.Resultado.TiempoExpiracionCodigoQR = string.IsNullOrEmpty(TExpiracion) ? (short)0 : short.Parse(TExpiracion);
                    Respuesta.Resultado.TiempoIntervaloConsultaCodigoQR = string.IsNullOrEmpty(IConsulta) ? (short)0 : short.Parse(IConsulta);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Respuesta.Descripcion = ex.Message;

            }

            return Respuesta;
        }

        /// <summary>
        /// Consulta el estado de un código QR y en caso de aprobado genera movimiento
        /// </summary>
        /// <param name="DatosConsultaCodigoQR"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseConsultaCodigoQR>?> ConsultaEstadoCodigoQRRecarga(RequestConsultaCodigoQR DatosConsultaCodigoQR)
        {
            RespuestaGeneral<ResponseConsultaCodigoQR>? DatoApiCredibanco = await ConsultaServicioApiCredibanco(DatosConsultaCodigoQR.IdGeneracionCodigoQR);
            if (DatoApiCredibanco != null && !DatoApiCredibanco.Error && DatoApiCredibanco.Resultado != null && DatoApiCredibanco.Resultado.EstadoCodigoQR != EnumEstadoCodigoQR.EnProceso)
            {
                GuardarEstadoTransaccionCodigoQR(DatosConsultaCodigoQR, DatoApiCredibanco.Resultado.EstadoCodigoQR, DatoApiCredibanco.Resultado.NumeroAprobacionCodigoQR, DatoApiCredibanco.Resultado.FranquiciaAprobacionCodigoQR);
            }

            return DatoApiCredibanco;
        }

        /// <summary>
        /// Consulta el api que se conecta al servicio de credibanco y consulta el estado del código QR
        /// </summary>
        /// <param name="DatosConsultaCodigoQR"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseConsultaCodigoQR>?> ConsultaServicioApiCredibanco(long IdGeneracionCodigoQR)
        {
            RespuestaGeneral<ResponseConsultaCodigoQR>? Respuesta;
            string ApiUrl = _configuration.GetRequiredSection("UrlApiMediosPagoCloud").Value + "api/Credibanco/ConsultaEstadoTransaccion";
            string? IPrimeraConsulta = _repositorio.ConsultaParametro("TiempoPrimeraConsultaCodigoQR");
            Respuesta = await _integraciones.SendRequestAsync<RespuestaGeneral<ResponseConsultaCodigoQR>?>(
                HttpMethod.Post,
                ApiUrl,
                parameters: new Dictionary<string, string> { { "IdGeneracionCodigoQR", IdGeneracionCodigoQR.ToString() }, { "TiempoConsultaCredibanco", IPrimeraConsulta ?? "0" } }
                );

            return Respuesta;
        }

        /// <summary>
        /// Cancelación código QR transacción
        /// </summary>
        /// <param name="requestConsultaEstadoTransaccion"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseCancelarQR>?> CancerlarCodigoQRRecarga(RequestCancelarCodigoQR DatosCodigoQR)
        {
            RespuestaGeneral<ResponseCancelarQR>? DatoApiCredibanco = await CancelarApiCredibanco(DatosCodigoQR.IdGeneracionCodigoQR);
            if (DatoApiCredibanco != null && !DatoApiCredibanco.Error && DatoApiCredibanco.Resultado != null)
            {
                if (DatoApiCredibanco.Resultado.Estado == EnumEstadoCodigoQR.Cancelado && DatosCodigoQR.Expirado)
                {
                    DatoApiCredibanco.Resultado.Estado = EnumEstadoCodigoQR.Expirado;
                }
                GuardarEstadoTransaccionCodigoQR(DatosCodigoQR, DatoApiCredibanco.Resultado.Estado, DatoApiCredibanco.Resultado.NumeroAprobacionCodigoQR, DatoApiCredibanco.Resultado.FranquiciaAprobacionCodigoQR);
            }

            return DatoApiCredibanco;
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

        /// <summary>
        /// Actualiza el registro de recarga local
        /// </summary>
        /// <param name="DatosConsultaCodigoQR"></param>
        /// <param name="EstadoCodigoQR"></param>
        /// <param name="NumeroAprobacion"></param>
        public void GuardarEstadoTransaccionCodigoQR(RequestConsultaCodigoQR DatosConsultaCodigoQR, EnumEstadoCodigoQR EstadoCodigoQR, string? NumeroAprobacion, string? FranquiciaAprobacion)
        {
            RespuestaGeneral<long> IdMovimiento = new() { Resultado = 0 };
            RecargaCodigoQrPrp? DatosRecarga = _repositorioRecarga.ConsultaRegistroCodigoQR(DatosConsultaCodigoQR);
            string? IUCCuentaPrepago = _repositorioRecarga.ConsultarIuc(DatosConsultaCodigoQR.TipoDocumento.ToString(), DatosConsultaCodigoQR.NumeroDocumento, (short)DatosConsultaCodigoQR.TipoPrepago);

            if (DatosRecarga != null && DatosRecarga.RcpProcesado != 1)
            {
                switch (EstadoCodigoQR)
                {
                    case EnumEstadoCodigoQR.Rechazado:
                    case EnumEstadoCodigoQR.Cancelado:
                    case EnumEstadoCodigoQR.Expirado:
                        DatosRecarga.RcpProcesado = 1;
                        break;
                    case EnumEstadoCodigoQR.Aprobado:
                        RequestMovimiento DatosMovimiento = new()
                        {
                            TipoDocumento = DatosConsultaCodigoQR.TipoDocumento,
                            NumeroDocumento = DatosConsultaCodigoQR.NumeroDocumento,
                            TipoPrepago = DatosConsultaCodigoQR.TipoPrepago,
                            TipoMovimiento = EnumTipoMovimiento.RecargaQR,
                            Valor = DatosRecarga.RcpValor,
                            NumeroAprobacion = NumeroAprobacion,
                            IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                            Usuario = _utilidades.ObtenerUsuario(),
                            Banco = "Inter Pay",
                            NumeroCuenta = IUCCuentaPrepago,
                            FranquiciaAprobacion = FranquiciaAprobacion,
                        };
                        IdMovimiento = _negocio.GenerarMovimiento(DatosMovimiento);
                        DatosRecarga.RcpProcesado = 1;
                        break;
                }

                DatosRecarga.RcpEstado = (short)EstadoCodigoQR;
                DatosRecarga.RcpIdMovimiento = IdMovimiento.Resultado;
                _repositorioRecarga.ActualizarRegistroCodigoQR(DatosRecarga);
            }
        }
        #endregion

        #region Nequi
        public async Task<RespuestaGeneral<ResponseRecargaNequi>> RecargaNequi(RequestRecargaInterpay request)
        {
            string usuario = "InterPay";
            string numeroTelefono = request.IdentificadorDestino.ToString();
            PrepagoClientePrp? idCliente = _repositorio.ConsultarClientePrepago(request.TipoDocumento, request.NumeroDocumento, request.TipoPrepago);
            long idTransaccion = await ObtenerIdTransaccion(request, usuario, numeroTelefono, idCliente!.PpcIdPrepagoCliente);//Comunicacion con api medios de pago

            RequestMovimiento requestMovimiento = new()
            {
                TipoDocumento = request.TipoDocumento,
                NumeroDocumento = request.NumeroDocumento,
                TipoPrepago = request.TipoPrepago,
                TipoMovimiento = EnumTipoMovimiento.RecargaNequi,
                Valor = 0, // El valor del movimiento se establece en 0 para no afectar el saldo del cliente
                Usuario = usuario,
                Banco = "Inter Pay",
                NumeroCuenta = idCliente!.PpcIuc,
                IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                ReportadoAcajaBanco = 1UL
            };

            RecargaInterPayPrp nuevaRecarga = new()
            {
                RipIdPrePagoCliente = idCliente!.PpcIdPrepagoCliente,
                RipIdRecargaMedioDePago = idTransaccion,
                RipIdMovimiento = 0,// Se inicializa en 0. El ID real del movimiento se actualizará dentro del método 'IngresarMovimientoCompleto'
                RipIdTipoMovimiento = (short)EnumTipoMovimiento.RecargaNequi,
                RipIdEstado = (short)EnumEstadoMovimiento.EnProceso,
                RipValor = request.ValorRecarga,
                RipFecha = _utilidades.ObtenerFechaColombia(),
            };

            RespuestaGeneral<long> respuestaMovimiento = _negocio.GenerarMovimiento(requestMovimiento, nuevaRecarga);
            if (respuestaMovimiento.Error)
            {
                RespuestaGeneral<ResponseRecargaNequi> respuestaError = new()
                {
                    Error = true,
                    Mensaje = respuestaMovimiento.Mensaje,
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
                await InsertarLogMediosDePago(idCliente.PpcIdPrepagoCliente, respuestaError.Resultado?.IdMovimiento, (short)respuestaError.StatusCode, request, respuestaError, EnumTipoPeticionMediosDePago.RecargaNequi.ToString());

                return respuestaError;
            }

            ResponseRecargaNequi resultado = new()
            {
                IdMovimiento = respuestaMovimiento.Resultado,
                EstadoRecarga = EnumEstadoMovimiento.EnProceso,
            };

            if (resultado != null)
            {
                string? TExpiracion = _repositorio.ConsultaParametro("TiempoExpiracionNequi");
                string? IConsulta = _repositorio.ConsultaParametro("TiempoIntervaloConsultaNequi");
                resultado.TiempoExpiracion = string.IsNullOrEmpty(TExpiracion) ? (short)0 : short.Parse(TExpiracion);
                resultado.TiempoIntervaloConsulta = string.IsNullOrEmpty(IConsulta) ? (short)0 : short.Parse(IConsulta);
            }

            RespuestaGeneral<ResponseRecargaNequi> respuestaExitosa = new()
            {
                Resultado = resultado,
                Mensaje = "Recarga iniciada correctamente.",
                StatusCode = (int)HttpStatusCode.OK
            };

            await InsertarLogMediosDePago(idCliente.PpcIdPrepagoCliente, resultado?.IdMovimiento, (short)respuestaExitosa.StatusCode, request, respuestaExitosa, EnumTipoPeticionMediosDePago.RecargaNequi.ToString());

            return respuestaExitosa;
        }

        private async Task<long> ObtenerIdTransaccion(RequestRecargaInterpay request, string usuario, string numeroTelefono, long idPrepagoCliente)
        {
            RequestGenerarRecargaNequi generarRecarga = new()
            {
                NumeroTelefono = numeroTelefono,
                Valor = request.ValorRecarga,
                Usuario = usuario,
                NumeroDocumento = request.NumeroDocumento,
            };

            string apiUrl = _configuration.GetRequiredSection("UrlApiNequiCloud").Value + "/api/PagosPush/EnviarNotificacionInterPay";

            RespuestaMediosDePago<long>? respuestaApi;

            try
            {
                respuestaApi = await _integraciones.SendRequestAsync<RespuestaMediosDePago<long>>(
                    HttpMethod.Post,
                    apiUrl,
                    content: generarRecarga
                );

                await InsertarLogMediosDePago(idPrepagoCliente, null, (short)(respuestaApi?.CodigoEstado ?? 200), generarRecarga, respuestaApi, EnumTipoPeticionMediosDePago.ObtenerIdTransaccionNequi.ToString());
            }
            catch (Exception ex)
            {
                await InsertarLogMediosDePago(idPrepagoCliente, null, 500, generarRecarga, ex.Message, EnumTipoPeticionMediosDePago.ObtenerIdTransaccionNequi.ToString());
                throw;
            }

            if (respuestaApi == null || !respuestaApi.RespuestaEstado || respuestaApi.Valores <= 0)
            {
                throw new InvalidDataException(respuestaApi?.Mensaje ?? "La API de Medios de Pago tuvo una respuesta inválida o incompleta.");
            }

            return respuestaApi.Valores;
        }
        #endregion

        #region Payzen
        public async Task<RespuestaGeneral<ResponseRecargaPayzen>> RecargaPayzen(RequestRecargaInterpay request)
        {
            RespuestaGeneral<ResponseRecargaPayzen> respuesta = new();
            PrepagoClientePrp? clientePrp = _repositorio.ConsultarClientePrepago(request.TipoDocumento, request.NumeroDocumento, request.TipoPrepago);

            //request para payzen
            RequestSolicitudPagoPayzen wsRequest = new()
            {
                IdOrigenPago = Constantes.idOrigenPago,
                IdMedioPago = Constantes.idMedioPago,
                TipoMoneda = Constantes.tipoMoneda,
                Valor = (long)request.ValorRecarga,
                Email = clientePrp?.PpcIdClienteNavigation.CppCorreoElectronico,
                Usuario = Constantes.usuario,
                NumeroDocumento = request.NumeroDocumento,
                MetodoPago = (int)(request.MetodoPago ?? EnumMetodoPagoPayzen.Todos)
            };

            ResponsePayzenWs<RespuestaServicios>? tokenResp = await ConsultaWsPayzen(wsRequest, clientePrp!.PpcIdPrepagoCliente);

            if (tokenResp == null || !tokenResp.RespuestaEstado || tokenResp.Valores == null || string.IsNullOrEmpty(tokenResp.Valores.FormToken))
            {
                respuesta.Error = true;
                respuesta.Mensaje = tokenResp?.Mensaje ?? tokenResp?.MensajeError ?? "Error obteniendo form token";
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                await InsertarLogMediosDePago(clientePrp?.PpcIdPrepagoCliente, null, (short)respuesta.StatusCode, wsRequest, respuesta, EnumTipoPeticionMediosDePago.RecargaPayzen.ToString());
                return respuesta;
            }

            RequestMovimiento requestMovimiento = new()
            {
                TipoDocumento = request.TipoDocumento,
                NumeroDocumento = request.NumeroDocumento,
                TipoPrepago = request.TipoPrepago,
                TipoMovimiento = EnumTipoMovimiento.RecargaPayZen,
                Valor = 0, // El valor del movimiento se establece en 0 para no afectar el saldo del cliente
                Usuario = Constantes.usuario,
                Banco = Constantes.banco,
                NumeroCuenta = clientePrp?.PpcIuc,
                IdAplicacion = _utilidades.ObtenerIdAplicacion(),
                ReportadoAcajaBanco = 1UL
            };

            RecargaInterPayPrp nuevaRecarga = new()
            {
                RipIdPrePagoCliente = clientePrp!.PpcIdPrepagoCliente,
                RipIdRecargaMedioDePago = tokenResp.Valores.IdSolicitud,
                RipIdMovimiento = 0, // Se inicializa en 0. El ID real del movimiento se actualizará dentro del método 'IngresarMovimientoCompleto'
                RipIdTipoMovimiento = (short)EnumTipoMovimiento.RecargaPayZen,
                RipIdEstado = (short)EnumEstadoMovimiento.EnProceso,
                RipValor = request.ValorRecarga,
                RipFecha = _utilidades.ObtenerFechaColombia(),
                RipFormToken = tokenResp.Valores.FormToken
            };

            RespuestaGeneral<long> respuestaMovimiento = _negocio.GenerarMovimiento(requestMovimiento, nuevaRecarga);

            if (respuestaMovimiento.Error)
            {
                respuesta.Error = true;
                respuesta.Mensaje = respuestaMovimiento.Mensaje;
                respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                await InsertarLogMediosDePago(clientePrp?.PpcIdPrepagoCliente,null, (short)respuesta.StatusCode, request, respuesta, EnumTipoPeticionMediosDePago.RecargaPayzen.ToString());
                return respuesta;
            }

            ResponseRecargaPayzen resultado = new()
            {
                IdMovimiento = respuestaMovimiento.Resultado,
                FormToken = tokenResp.Valores.FormToken,
                EstadoRecarga = EnumEstadoMovimiento.EnProceso,
            };

            if (resultado != null)
            {
                string? TExpiracion = _repositorio.ConsultaParametro("TiempoExpiracionPayzen");
                string? IConsulta = _repositorio.ConsultaParametro("TiempoIntervaloConsultaPayzen");
                resultado.TiempoExpiracion = string.IsNullOrEmpty(TExpiracion) ? (short)0 : short.Parse(TExpiracion);
                resultado.TiempoIntervaloConsulta = string.IsNullOrEmpty(IConsulta) ? (short)0 : short.Parse(IConsulta);
            }

            RespuestaGeneral<ResponseRecargaPayzen> respuestaExitosa = new()
            {
                Resultado = resultado,
                Mensaje = "Recarga iniciada correctamente.",
                StatusCode = (int)HttpStatusCode.OK
            };

            await InsertarLogMediosDePago(clientePrp.PpcIdPrepagoCliente, resultado?.IdMovimiento, (short)respuestaExitosa.StatusCode, request, respuestaExitosa, EnumTipoPeticionMediosDePago.RecargaPayzen.ToString());

            return respuestaExitosa;
        }

        private async Task<ResponsePayzenWs<RespuestaServicios>?> ConsultaWsPayzen(RequestSolicitudPagoPayzen wsRequest, long idPrepagoCliente)
        {
            string apiUrl = _configuration.GetRequiredSection("UrlApiNequiCloud").Value + "/api/PagoPayZen/PostTokenFormPayZen";
            ResponsePayzenWs<RespuestaServicios>? tokenResp;

            try
            {
                tokenResp = await _integraciones.SendRequestAsync<ResponsePayzenWs<RespuestaServicios>>(
                    HttpMethod.Post,
                    apiUrl,
                    content: wsRequest
                );
                await InsertarLogMediosDePago(idPrepagoCliente, null, 200, wsRequest, tokenResp, EnumTipoPeticionMediosDePago.ConsultaWsPayzen.ToString());
            }
            catch (Exception ex)
            {
                await InsertarLogMediosDePago(idPrepagoCliente, null, 500, wsRequest, ex.Message, EnumTipoPeticionMediosDePago.ConsultaWsPayzen.ToString());
                throw;
            }

            return tokenResp;
        }
        #endregion

        #region TransversalNequiPayzen
        public async Task<RespuestaGeneral<ResponseConsultaEstadoRecarga>?> ConsultaEstadoRecarga(RequestConsultaEstadoRecarga DatosConsulta)
        {
            RespuestaGeneral<ResponseConsultaEstadoRecarga>? respuesta = new();
            ResponseConsultaEstadoRecarga? RespuestaDatosConsulta = await _repositorioRecarga.ConsultaEstadoRecarga(DatosConsulta);

            if (RespuestaDatosConsulta == null)
            {
                respuesta.Mensaje = "No se encontraron datos de consulta";
                respuesta.StatusCode = (int)HttpStatusCode.NoContent;
                return respuesta;
            }

            respuesta.Mensaje = "Datos encontrados correctamente";
            respuesta.StatusCode = (int)HttpStatusCode.OK;
            respuesta.Resultado = RespuestaDatosConsulta;
            return respuesta;
        }

        public async Task<RespuestaMediosDePago<ResponseNotificacionEstado>> ProcesarNotificacionEstado(RequestNotificacionTransaccionMediosDePago notificacion)
        {
            (RecargaInterPayPrp? recarga, RespuestaMediosDePago<ResponseNotificacionEstado>? errorResponse) = await ValidarYPrepararRecarga(notificacion);

            if (errorResponse != null || recarga == null)
            {
                RespuestaMediosDePago<ResponseNotificacionEstado> respuestaFinalError = errorResponse ?? new()
                {
                    CodigoEstado = (int)HttpStatusCode.InternalServerError,
                    RespuestaEstado = false,
                    Mensaje = "Ocurrió un error inesperado durante la validación."
                };

                await InsertarLogMediosDePago(recarga?.RipIdPrePagoCliente, recarga?.RipIdMovimiento, (short)respuestaFinalError.CodigoEstado, notificacion, respuestaFinalError, EnumTipoPeticionMediosDePago.ProcesarNotificacionEstado.ToString());
                return respuestaFinalError;
            }

            ResponseNotificacionEstado resultadoTransaccion = new()
            {
                IdMovimiento = recarga.RipIdMovimiento,
                Referencia = recarga.RipIdPrePagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento
            };

            if (recarga.RipIdEstado == (short)EnumEstadoMovimiento.Aprobado)
            {
                RespuestaMediosDePago<ResponseNotificacionEstado> respuestaYaAprobada = new()
                {
                    CodigoEstado = (int)HttpStatusCode.OK,
                    RespuestaEstado = true,
                    Mensaje = "La recarga ya se encuentra aprobada y no puede ser modificada.",
                    Valores = resultadoTransaccion
                };

                await InsertarLogMediosDePago(recarga.RipIdPrePagoCliente, recarga.RipIdMovimiento, (short)respuestaYaAprobada.CodigoEstado, notificacion, respuestaYaAprobada, EnumTipoPeticionMediosDePago.ProcesarNotificacionEstado.ToString());
                return respuestaYaAprobada;
            }

            short estadoGeneral = DeterminarEstadoGeneral(notificacion.IdEstado);
            short? tiposPayzen = DeterminarTipoMovimientoPayzen(notificacion.TipoMovimiento);

            if (estadoGeneral == (short)EnumEstadoMovimiento.Aprobado)
            {
                await ProcesarRecargaAprobada(recarga, notificacion, estadoGeneral, tiposPayzen);
            }
            else
            {
                await _repositorioRecarga.ActualizarDatosRecargaInter(recarga.RipIdRecargaInterPay, estadoGeneral, tiposPayzen, esRechazado: true);
            }

            RespuestaMediosDePago<ResponseNotificacionEstado> respuestaExitosa = new()
            {
                CodigoEstado = (int)HttpStatusCode.OK,
                RespuestaEstado = true,
                Mensaje = "Notificación procesada con éxito.",
                Valores = resultadoTransaccion
            };

            await InsertarLogMediosDePago(recarga.RipIdPrePagoCliente, recarga.RipIdMovimiento, (short)respuestaExitosa.CodigoEstado, notificacion, respuestaExitosa, EnumTipoPeticionMediosDePago.ProcesarNotificacionEstado.ToString());

            return respuestaExitosa;
        }

        private static short DeterminarEstadoGeneral(short idEstadoNotificacion)
        {
            bool esPagado = idEstadoNotificacion == (short)EnumEstadosNequi.Pagado ||
                            idEstadoNotificacion == (short)EnumEstadosPayzen.Pagado;

            return esPagado ? (short)EnumEstadoMovimiento.Aprobado : (short)EnumEstadoMovimiento.Rechazado;
        }

        private static short? DeterminarTipoMovimientoPayzen(short? tipoMovimientoNotificacion)
        {
            bool esPayzen = tipoMovimientoNotificacion == (short)EnumTipoMovimiento.RecargaPayzenTD_TC ||
                            tipoMovimientoNotificacion == (short)EnumTipoMovimiento.RecargaPayzenPSE;

            return esPayzen ? tipoMovimientoNotificacion : null;
        }

        private async Task<(RecargaInterPayPrp? Recarga, RespuestaMediosDePago<ResponseNotificacionEstado>? ErrorResponse)> ValidarYPrepararRecarga(RequestNotificacionTransaccionMediosDePago notificacion)
        {
            RecargaInterPayPrp? recarga = await _repositorioRecarga.ConsultarIdRecargaAsync(notificacion.IdTransaccion);

            if (recarga == null)
            {
                RespuestaMediosDePago<ResponseNotificacionEstado> respuestaError = new()
                {
                    CodigoEstado = (int)HttpStatusCode.NotFound,
                    RespuestaEstado = false,
                    Mensaje = "El IdTransaccion no corresponde a ninguna recarga existente."
                };
                return (null, respuestaError);
            }

            // Si todas las validaciones pasan, devuelve la información necesaria y null en el error.
            return (recarga, null);
        }

        private async Task ProcesarRecargaAprobada(RecargaInterPayPrp recarga, RequestNotificacionTransaccionMediosDePago notificacion, short estadoGeneral, short? tiposPayzen)
        {
            DateTime fechaTransaccion = _utilidades.ObtenerFechaColombia();
            TipoMovimientoPrp? tipoMovimiento = _repositorio.ObtenertiposMovimientos()
                .FirstOrDefault(x => x.TmppIdTipoMovimiento == recarga.RipIdTipoMovimiento);

            // Se añade la 'm' al 0 para que sea de tipo decimal
            (decimal valorIngreso, decimal valorEgreso) = (tipoMovimiento?.TmppIdTipoMovimientoContableNavigation.TmcppIdTipoMovimientoContable == 1)
                ? (recarga.RipValor * -1, 0m)
                : (0m, recarga.RipValor * -1);

            await _repositorioRecarga.ProcesarActualizacionCompleta(recarga, estadoGeneral, notificacion, valorIngreso, valorEgreso, tiposPayzen, fechaTransaccion);
        }

        public async Task InsertarLogMediosDePago(long? IdPrepagoCliente, long? IdMovimiento, short StatusCode, object Request, object? Response, string TipoPeticion)
        {
            LogMediosDePagoPrp DatosLog = new()
            {
                LmpIdPrepagoCliente = IdPrepagoCliente,
                LmpIdMovimiento = IdMovimiento,
                LmpStatusCode = StatusCode,
                LmpRequest = JsonSerializer.Serialize(Request),
                LmpResponse = JsonSerializer.Serialize(Response),
                LmpFechaTransaccion = _utilidades.ObtenerFechaColombia(),
                LmpTipoPeticion = TipoPeticion
            };
            await _repositorioRecarga.InsertarLogMediosDePago(DatosLog);
        }
        #endregion
    }
}
