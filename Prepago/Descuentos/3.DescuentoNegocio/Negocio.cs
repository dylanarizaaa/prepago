using _2.DescuentoContratoDatos.ModelosPrepago;
using _3.DescuentoNegocio.Interface;
using _4.DescuentoDatos.Interface;
using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Diccionario;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;
using _6.DescuentoTransversal.Interface;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Net;


namespace _3.DescuentoNegocio
{
    public class Negocio(IRepositorio _repositorio, IUtilidades _utilidades, IConfiguration _configuration, IIntegraciones _integraciones, IDescuentosCache _descuentosCache) : INegocio
    {

        #region DescuentoPersonalizado

        public async Task<RespuestaGeneral<bool>> AgregarDescuento(RequestDescuento request)
        {
            DescuentoInterPayPrp descuento = MapearObjetoDescuentoInterPayPrps(request);
            List<DescuentoConceptoInterpayPrp> conceptos = MapearObjetoDescuentoConceptoInterPayPrps(request);

            if (descuento == null || conceptos == null)
            {
                return new()
                {
                    Resultado = false,
                    Descripcion = "Error al mapear el descuento. El resultado fue null",
                    Error = true,
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "Error al mapear el descuento."
                };

            }    
            
            await LimpiarDescuentoCacheCliente(request.IdCliente);
            bool resultado = await _repositorio.AgregarDescuento(descuento, conceptos, _utilidades.ObtenerUsuario());

            if (resultado == true)
            {
                return new()
                {
                    Resultado = resultado,
                    Descripcion = "Exitoso",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "Se agrega descuento correctamente"
                };
            }

            return new()
            {
                Resultado = resultado,
                Descripcion = "Fallido",
                Error = true,
                StatusCode = (int)HttpStatusCode.UnprocessableEntity,
                Mensaje = "Error al agregar descuento personalizado"
            };
            
        }

        /// <summary>
        /// Metodo para obtener el ultimo descuento por identificacion
        /// </summary>
        /// <param name="numeroDocumento"></param>
        /// <param name="tipoDocumento"></param>
        /// <param name="tipoPrepago"></param>
        /// <returns></returns>
        public async Task<RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>> ConsultarUltimoDescuentoxIdentificacion(string numeroDocumento, EnumTipoDocumento tipoDocumento, EnumTipoPrepago tipoPrepago = EnumTipoPrepago.PortalClientes)
        {
            (ResponseCliente? datosCliente, RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>? errorCliente) = await ObtenerCliente(numeroDocumento, tipoDocumento, tipoPrepago);

            if (errorCliente != null)
            {
                return errorCliente;
            }

            string cacheDescuento = _descuentosCache.CreateKey(EnumLlavesCache.DescuentoUsuario, numeroDocumento, tipoDocumento, tipoPrepago);

            Func<Task<ResponseDescuentoConsumoExterno?>> solicitudDescuento =
                async () =>
                {
                    return await ObtenerDatosDescuento(numeroDocumento, tipoDocumento, tipoPrepago);
                };

            ResponseDescuentoConsumoExterno? datosDescuento = await ConsultarDesdeCache(cacheDescuento, solicitudDescuento);

            return new RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>()
            {
                Resultado = new ResponseClienteDescuentoConsumoExterno
                {
                    Cliente = datosCliente!,
                    Descuento = datosDescuento!
                },
                Descripcion = "Exitoso",
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Exitoso"
            };
        }

        private async Task<(ResponseCliente? Cliente, RespuestaGeneral<ResponseClienteDescuentoConsumoExterno>? Error)> ObtenerCliente(string numeroDocumento, EnumTipoDocumento tipoDocumento, EnumTipoPrepago tipoPrepago)
        {
            string clienteCache = _descuentosCache.CreateKey(EnumLlavesCache.InformacionUsuario, numeroDocumento, tipoDocumento, tipoPrepago);

            async Task<PrepagoClientePrp?> solicitudDescuento()
            {
                return await _repositorio.ConsultarCuentaPrepago(numeroDocumento, tipoDocumento, (short)tipoPrepago, (short)EnumEstadoPrepago.Activo);
            }

            PrepagoClientePrp? infoCliente = await ConsultarDesdeCache(clienteCache, solicitudDescuento);

            if (infoCliente == null)
            {
                RespuestaGeneral<ResponseClienteDescuentoConsumoExterno> errorResponse = new()
                {
                    Resultado = new(),
                    Error = true,
                    Mensaje = "El cliente no existe o no se encuentra activo",
                    Descripcion = "No se encontraron registros válidos del cliente",
                    StatusCode = (int)HttpStatusCode.NoContent
                };
                return (null, errorResponse);
            }

            ResponseCliente datosCliente = new()
            {
                IdCliente = infoCliente.PpcIdPrepagoCliente,
                DocumentoCliente = infoCliente.PpcIdClienteNavigation.CppNumeroDocumento,
                NombreCliente = string.Format("{0} {1}",
                    infoCliente.PpcIdClienteNavigation.CppPrimerNombre,
                    infoCliente.PpcIdClienteNavigation.CppPrimerApellido)
            };

            return (datosCliente, null);
        }

        private async Task<ResponseDescuentoConsumoExterno> ObtenerDatosDescuento(string numeroDocumento, EnumTipoDocumento tipoDocumento, EnumTipoPrepago tipoPrepago)
        {
            DescuentoInterPayPrp? descuentoConsultado = await _repositorio.ConsultarUltimoDescuentoxIdentificacion(numeroDocumento, tipoDocumento, tipoPrepago);

            if (descuentoConsultado != null)
            {
                return MapearDescuento(descuentoConsultado);
            }

            return ObtenerDescuentoBaseFallback();
        }

        private static ResponseDescuentoConsumoExterno MapearDescuento(DescuentoInterPayPrp descuento)
        {
            return descuento.DipIdTipoDescuento switch
            {
                (short)EnumTipoDescuento.Automático => MapearDescuentoAutomatico(descuento),
                (short)EnumTipoDescuento.Personalizado => MapearDescuentoPersonalizado(descuento),
                _ => throw new InvalidOperationException($"Tipo de descuento no soportado: {descuento.DipIdTipoDescuento}")
            };
        }

        private static ResponseDescuentoConsumoExterno MapearDescuentoAutomatico(DescuentoInterPayPrp descuento)
        {
            RangoEnviosDescuentoPrp? rango = descuento.DipIdRangoNavigation;

            List<ResponseDetalleConcepto> conceptos = rango?.RangoConceptoDescuentoPrps != null
                ? [.. rango.RangoConceptoDescuentoPrps.Select(rc => new ResponseDetalleConcepto
                    {
                        CodigoConcepto = rc.RcdIdConceptoNavigation.CdeCodigoConcepto,
                        NombreConcepto = rc.RcdIdConceptoNavigation.CdeNombreConcepto,
                        Porcentaje = rc.RcdPorcentajeDescuento
                    })]
                : [];

            return new ResponseDescuentoConsumoExterno
            {
                FechaCambio = descuento.DipFecha,
                Acta = descuento.DipActa,
                FechaVigencia = rango?.RedIdPeriodoNavigation?.PedFechaFin,
                Conceptos = conceptos
            };
        }

        private static ResponseDescuentoConsumoExterno MapearDescuentoPersonalizado(DescuentoInterPayPrp descuento)
        {
            List<ResponseDetalleConcepto> conceptos = [.. descuento.DescuentoConceptoInterpayPrps
                .Select(dc => new ResponseDetalleConcepto
                {
                    CodigoConcepto = dc.DciIdConceptoNavigation.CdeCodigoConcepto,
                    NombreConcepto = dc.DciIdConceptoNavigation.CdeNombreConcepto,
                    Porcentaje = dc.DciPorcentajeDescuento
                })];

            return new ResponseDescuentoConsumoExterno
            {
                FechaCambio = descuento.DipFecha,
                Acta = descuento.DipActa,
                FechaVigencia = descuento.DipFechaVigencia,
                Conceptos = conceptos
            };
        }

        private ResponseDescuentoConsumoExterno ObtenerDescuentoBaseFallback()
        {
            (int Valor, string Nombre, string Concepto)? datosDescuentoBase = ConsultarDescuentoInterPayBase();

            return new ResponseDescuentoConsumoExterno
            {
                FechaCambio = _utilidades.ObtenerFechaColombia(),
                FechaVigencia = null,
                Conceptos = datosDescuentoBase.HasValue
                    ? [ new()
                        {
                            CodigoConcepto = EnumConceptoDescuento.Flete.ToString(),
                            NombreConcepto = datosDescuentoBase.Value.Nombre,
                            Porcentaje = datosDescuentoBase.Value.Valor
                        }
                      ]
                    : []
            };
        }

        private (int Valor, string Nombre, string Concepto)? ConsultarDescuentoInterPayBase()
        {
            string keyActivo = EnumParametros.AplicarDescuentoBasePrepago.ToString();
            string keyValor = EnumParametros.DescuentoPrepagoBase.ToString();
            string keyNombre = EnumParametros.NombreDescuentoBase.ToString();
            string keyConcepto = EnumParametros.ConceptoDescuentoBase.ToString();

            List<ParametrosPrepagoPrp> resultados = _repositorio.ConsultarParametros(
            [
                keyActivo, keyValor, keyNombre, keyConcepto
            ]);

            Dictionary<string, string> mapaParametros = resultados
                .ToDictionary(k => k.PprIdParametro, v => v.PprValorParametro);

            if (mapaParametros.GetValueOrDefault(keyActivo) != "1")
            {
                return null;
            }

            if (int.TryParse(mapaParametros.GetValueOrDefault(keyValor), out int valorNumerico))
            {
                return (
                    Valor: valorNumerico,
                    Nombre: mapaParametros.GetValueOrDefault(keyNombre) ?? string.Empty,
                    Concepto: mapaParametros.GetValueOrDefault(keyConcepto) ?? string.Empty
                );
            }

            return null;
        }

        public async Task<RespuestaGeneral<bool>> EliminarDescuento(long idCliente)
        {
            List<DescuentoInterPayPrp> descuentosExistentes = _repositorio.ConsultarDescuentoExistentePorCliente(idCliente);

            if (descuentosExistentes.Count == 0)
            {
                return new()
                {
                    Resultado = false,
                    Descripcion = "Fallido",
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "El cliente no tiene descuentos personalizados actualmente"
                };
            }

            await LimpiarDescuentoCacheCliente(idCliente);
            bool resultado = await _repositorio.EliminarDescuento(descuentosExistentes, _utilidades.ObtenerUsuario());

            if (resultado == true)
            {
                return new()
                {
                    Resultado = resultado,
                    Descripcion = "Exitoso",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "Descuento Eliminado"
                };
            }
            else
            {
                return new()
                {
                    Resultado = resultado,
                    Descripcion = "Fallido",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "Error al eliminar descuento personalizado"
                };
            }
        }

        public async Task<RespuestaGeneral<ResponseConsultaDescuentosPaginado>> ListarDescuentosCliente(RequestPaginarDescuentos request)
        {
            PrepagoClientePrp? cuentaPrepago = await _repositorio.ConsultarCuentaPrepago(request.NumeroIdentificacion.ToString(), request.TipoIdentificacion, (short)EnumEstadoPrepago.Activo, (short)EnumTipoDescuento.Personalizado);
            ResponseConsultaDescuentosPaginado DescuentosProcesados = new();

            if (cuentaPrepago != null)
            {
                DescuentosProcesados = await _repositorio.ConsultarDescuentosIdCliente(cuentaPrepago, request);
                
                if (DescuentosProcesados != null)

                return new()
                {
                    Resultado = DescuentosProcesados,
                    Descripcion = "Exitoso",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "Exitoso"
                };
                else
                {
                    return new()
                    {
                        Resultado = DescuentosProcesados,
                        Error = true,
                        StatusCode = (int)HttpStatusCode.NotFound,
                        Mensaje = "El cliente no tiene descuentos configurados.",
                        Descripcion = "Descuentos no encontrados."
                    };
                }
            }
            else
            {
                return new()
                {
                    Resultado = DescuentosProcesados,   
                    Error = true,
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "El cliente no tiene una cuenta prepago activa.",
                    Descripcion = "Cuenta prepago no encontrada"
                };
            }
        }

        public async Task<RespuestaGeneral<ResponseDescuentoDetalle>> ConsultaDetalleDescuento(long idCliente, int idDescuento)
        {
            ResponseDescuentoDetalle? resultado = await _repositorio.ConsultarDetalleDescuento(idCliente, idDescuento);
            if (resultado == null)
            {
                return new ()
                {
                    Resultado = resultado,
                    Descripcion = "Fallido",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "El descuento no cuenta con detalle"
                };
            }
            else
            {
                return new()
                {
                    Resultado = resultado,
                    Descripcion = "Exitoso",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "Exitoso"
                };
            }
        }

        private DescuentoInterPayPrp MapearObjetoDescuentoInterPayPrps(RequestDescuento request)
        {
            DescuentoInterPayPrp descuento = new()
            {
                DipIdPrepagoCliente = request.IdCliente,
                DipActa = request.Acta,
                DipIdTipoDescuento = (int)EnumTipoDescuento.Personalizado,
                DipFechaVigencia = request.FechaVigencia,
                DipUsuarioCreacion = _utilidades.ObtenerUsuario(),
                DipFecha = _utilidades.ObtenerFechaColombia()
            };
            return descuento;
        }

        private List<DescuentoConceptoInterpayPrp> MapearObjetoDescuentoConceptoInterPayPrps(RequestDescuento request)
        {
            List<DescuentoConceptoInterpayPrp> conceptos = request.ConceptoDescuento?
                .Select(concepto => new DescuentoConceptoInterpayPrp
                {
                    DciIdConcepto = concepto.IdConcepto,
                    DciPorcentajeDescuento = concepto.PorcentajeDescuentoConcepto,
                    DciFechaVigencia = request.FechaVigencia,
                    DciFechaCreacion = _utilidades.ObtenerFechaColombia(),
                    DciUsuarioCreacion = _utilidades.ObtenerUsuario()
                })
                .ToList()
                ?? [];
            return conceptos;

        }

        private async Task<TResult?> ConsultarDesdeCache<TResult>(string llave, Func<Task<TResult?>> metodo, double duracionMinutos = 60){
            return await _descuentosCache.GetOrCreateCachedValueAsync(
                key: llave,
                callback: metodo,
                duration: TimeSpan.FromMinutes(duracionMinutos)
            );
        }
        private async Task LimpiarDescuentoCacheCliente(long idCliente)
        {
            try
            {
                PrepagoClientePrp? cliente = await _repositorio.ConsultarCuentaPrepagoXIdClientePrepago(idCliente);
                EnumTipoPrepago tipoPrepago = (EnumTipoPrepago) cliente?.PpcIdTipoPrepago;

                string cacheDescuento = _descuentosCache.CreateKey(
                    EnumLlavesCache.DescuentoUsuario, 
                    cliente.PpcIdClienteNavigation.CppNumeroDocumento, 
                    cliente.PpcIdClienteNavigation.CppIdTipoDocumento,
                    tipoPrepago.ToString());

                _descuentosCache.ClearCache(cacheDescuento);
            }
            catch (Exception ex) { 
                Console.WriteLine("Error borrando descuento en cache"  + ex.ToString());
            }
        }
        #endregion

        #region DescuentoAutomatico

        public RespuestaGeneral<List<ResponseConceptos>> ObtenerListaDeConceptos()
        {
            List<ConceptoDescuentoPrp> dataRepositorio = _repositorio.ConsultarConceptos();
            
            List<ResponseConceptos> responseConceptos = [.. dataRepositorio
               .Where(item => item.CdeActivo == 1)
               .Select(item => new ResponseConceptos
               {
                   IdConcepto = item.CdeIdConcepto,
                   NombreConcepto = item.CdeNombreConcepto
               })];
            
            if (responseConceptos.Count == 0)
            {
                return new RespuestaGeneral<List<ResponseConceptos>>
                {
                    Resultado = [],
                    Error = false,
                    Descripcion = "Consulta completada.",
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "No se encontraron conceptos creados."
                };
            }
            
            return new RespuestaGeneral<List<ResponseConceptos>>
            {
                Resultado = responseConceptos,
                Error = false,
                Descripcion = "Consulta exitosa.",
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = $"Se encontraron {responseConceptos.Count} conceptos creados."
            };
        }

        public async Task<RespuestaGeneral<List<RangoDetalle>>> ConsultarRangosDescuentoPeriodo(int idPeriodo)
        {
            List<RangoDetalle> response = await _repositorio.ConsultarReglaDetallePorIdPeriodoAsync(idPeriodo);
            
            if (response.Count == 0)
            {
                return new RespuestaGeneral<List<RangoDetalle>>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "No se encontraron registros de ese periodo",
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "Datos no encontrados."
                };
            }
            
            return new RespuestaGeneral<List<RangoDetalle>> 
            {
                Resultado = response,
                Error = false,
                Descripcion = "Consulta exitosa.",
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontro una regla creada."
            };
        }


        public async Task<RespuestaGeneral<bool>> InsertarPeriodoDescuento(RequestRangoEnvioDescuento request)
        {
            RespuestaGeneral<bool> validacion = ValidacionesInsertarPeriodoDescuento(request);
            if (validacion.Error) return validacion;

            List<(DateTime Inicio, DateTime Fin)> periodosGenerados = GenerarPeriodos(request.FechaVigenciaDesde, request.Periodicidad, request.DiasPeriodo);
            DateTime fechaInicioTotal = request.FechaVigenciaDesde;
            DateTime fechaFinTotal = periodosGenerados[^1].Fin;

            RespuestaGeneral<bool>? respuestaAdvertencia = await GestionarCancelacion(
                request.ConfirmarAnulacion, 
                fechaInicioTotal, 
                fechaFinTotal, 
                [(int)EnumEstadoRangoDescuento.Pendiente]
            );

            if (respuestaAdvertencia != null) return respuestaAdvertencia;

            PeriodoEnviosDescuentoPrp nuevaRegla = MapearObjetoRangoEnviosDescuentoPrps(request);
            nuevaRegla.PedFechaInicio = fechaInicioTotal;
            nuevaRegla.PedFechaFin = fechaFinTotal;

            List<HistorialEjecucionDescuentoAutomaticoPrp> historial = MapearHistorialEjecucion(0, periodosGenerados);

            await _repositorio.InsertarReglasConHistorial(nuevaRegla, historial);
            await EnviarNotificacionReglas(true);

            ApiMensajes.Routes.TryGetValue(EnumMensajes.CrecionReglaExitosa, out string? mensajeExito);
            return new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                Descripcion = mensajeExito,
                Mensaje = mensajeExito,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        private RespuestaGeneral<bool> ValidacionesInsertarPeriodoDescuento(RequestRangoEnvioDescuento RangoDescuento)
        {
            RespuestaGeneral<bool> Respuesta = new();
            DateTime FechaActual = _utilidades.ObtenerFechaColombia();
            DateTime fechaSistemaSinHora = FechaActual.Date;
            DateTime fechaInicioReglaSinHora = RangoDescuento.FechaVigenciaDesde.Date;
            bool Error = false;
            string? MensajeError = null;
            string? DescripcionError = null;
            string? ResultadoDiccionario = null;
            const string ERROR = "Error";

            //Reglas de validación basicas

            if (fechaInicioReglaSinHora < fechaSistemaSinHora)
            {
                Error = true;
                ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorCreacionDiaAnterior, out ResultadoDiccionario);
                MensajeError = ResultadoDiccionario ?? ERROR;
            }
            else if (fechaInicioReglaSinHora == fechaSistemaSinHora)
            {
                Error = true;
                ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorCreacionDiaActual, out ResultadoDiccionario);
                MensajeError = ResultadoDiccionario ?? ERROR;
            }
            else if (RangoDescuento.FechaVigenciaDesde > RangoDescuento.FechaVigenciaHasta)
            {
                Error = true;
                ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorFechaVigenciaInicioMayorFechaVigenciaFin, out ResultadoDiccionario);
                MensajeError = ResultadoDiccionario;
            }

            foreach (RequestRangos rango in RangoDescuento.Rangos)
            {
                if (rango.RangoConcepto.Any(c => c.PorcentajeDescuento <= 0))
                {
                    Error = true;
                    ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorPorcentajeEnCero, out ResultadoDiccionario);
                    MensajeError = ResultadoDiccionario;
                    break;
                }
                else if (rango.RangoDesde < 0 || rango.RangoHasta < 0)
                {
                    Error = true;
                    ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorRangoNegativo, out ResultadoDiccionario);
                    MensajeError = ResultadoDiccionario;
                    break;
                }
                else if (rango.RangoDesde >= rango.RangoHasta)
                {
                    Error = true;
                    ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorRangoInvalido, out ResultadoDiccionario);
                    MensajeError = ResultadoDiccionario;
                    break;
                }
            }

            if (Error)
            {
                return new RespuestaGeneral<bool>()
                {
                    Resultado = false,
                    Descripcion = MensajeError ?? ERROR,
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = ERROR
                };
            }

            if (VerificarSolapamientoInterno(RangoDescuento.Rangos))
            {
                ApiMensajes.Routes.TryGetValue(EnumMensajes.ErrorSolapamientoRangosInterno, out ResultadoDiccionario);
                MensajeError = ResultadoDiccionario;

                ApiMensajes.Routes.TryGetValue(EnumMensajes.DescripcionSolapamientoRangosInterno, out ResultadoDiccionario);
                DescripcionError = ResultadoDiccionario;

                return new RespuestaGeneral<bool>()
                {
                    Resultado = false,
                    Descripcion = DescripcionError,
                    Error = true,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = MensajeError
                };
            }

            ApiMensajes.Routes.TryGetValue(EnumMensajes.ExitoReglasValidadas, out ResultadoDiccionario);

            Respuesta.Resultado = true;
            Respuesta.Descripcion = ResultadoDiccionario;
            Respuesta.Error = false;
            Respuesta.StatusCode = (int)HttpStatusCode.OK;
            Respuesta.Mensaje = ResultadoDiccionario;
            return Respuesta;
        }

        private async Task<RespuestaGeneral<bool>?> GestionarCancelacion(bool confirmarAnulacion, DateTime fechaInicio, DateTime fechaFin, List<int> estadosACancelar, int? idPeriodoAExcluir = null)
        {
            RequestRangoEnvioDescuento filtroTotal = new()
            {
                FechaVigenciaDesde = fechaInicio,
                FechaVigenciaHasta = fechaFin,
            };

            List<RangoEnviosDescuentoPrp> reglasSolapadas = _repositorio.ConsultarReglasSolapadas(filtroTotal, estadosACancelar);

            List<int> idsCancelar = [.. reglasSolapadas
                .Where(r => !idPeriodoAExcluir.HasValue || r.RedIdPeriodo != idPeriodoAExcluir.Value)
                .Select(r => r.RedIdPeriodo)
                .Distinct()];

            if (idsCancelar.Count > 0 && !confirmarAnulacion)
            {
                return new RespuestaGeneral<bool>
                {
                    Resultado = false,
                    Error = false,
                    Mensaje = "Existen reglas activas que serán canceladas. ¿Desea continuar?",
                    Descripcion = $"Se cancelarán {idsCancelar.Count} reglas existentes. Debe confirmar la anulación.",
                    StatusCode = (int)HttpStatusCode.Accepted
                };
            }

            if (idsCancelar.Count > 0 && confirmarAnulacion)
            {
                await _repositorio.CancelarReglasExistentes(idsCancelar);
            }

            return null;
        }

        private static List<(DateTime Inicio, DateTime Fin)> GenerarPeriodos(DateTime inicio, short periodicidad, short diasPeriodo)
        {
            List<(DateTime Inicio, DateTime Fin)> periodos = [];
            DateTime fechaInicioActual = inicio;

            for (int i = 0; i < periodicidad; i++)
            {
                DateTime fechaFinActual = fechaInicioActual.AddDays(diasPeriodo - 1);

                periodos.Add((fechaInicioActual, fechaFinActual));

                fechaInicioActual = fechaFinActual.AddDays(1);
            }
            return periodos;
        }

        private static bool VerificarSolapamientoInterno(List<RequestRangos> rangos)
        {
            for (int i = 0; i < rangos.Count; i++)
            {
                for (int j = i + 1; j < rangos.Count; j++)
                {
                    RequestRangos rangoA = rangos[i];
                    RequestRangos rangoB = rangos[j];
                    if (rangoA.RangoDesde < rangoB.RangoHasta && rangoA.RangoHasta > rangoB.RangoDesde)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private PeriodoEnviosDescuentoPrp MapearObjetoRangoEnviosDescuentoPrps(RequestRangoEnvioDescuento request)
        {
            DateTime fechaActual = _utilidades.ObtenerFechaColombia();
            string usuario = _utilidades.ObtenerUsuario();
            int dias = request.DiasPeriodo > 0 ? request.DiasPeriodo : 1;

            PeriodoEnviosDescuentoPrp periodo = new()
            {
                PedIdEstado = (int)EnumEstadoRangoDescuento.Pendiente,
                PedIdForma = request.IdFormaDescuento,
                PedFechaInicio = request.FechaVigenciaDesde,
                PedFechaFin = request.FechaVigenciaHasta,
                PedFechaCreacion = fechaActual,
                PedUsuarioCreacion = usuario,

                RangoEnviosDescuentoPrps = [.. request.Rangos.Select(r => new RangoEnviosDescuentoPrp
                {
                    RedRangoDesde = r.RangoDesde,
                    RedRangoHasta = r.RangoHasta,
                    RedRangoDesdePromedio = Math.Round((decimal)r.RangoDesde / dias, 2),
                    RedRangoHastaPromedio = Math.Round((decimal)r.RangoHasta / dias, 2),
                    RedFechaCreacion = fechaActual,
                    RedUsuarioCreacion = usuario,

                    RangoConceptoDescuentoPrps = [.. r.RangoConcepto.Select(rc => new RangoConceptoDescuentoPrp
                    {
                        RcdIdConcepto = rc.IdConcepto,
                        RcdPorcentajeDescuento = rc.PorcentajeDescuento,
                        RcdFechaCreacion = fechaActual,
                        RcdUsuarioCreacion = usuario,
                    })]
                })]
            };

            return periodo;
        }

        private static List<HistorialEjecucionDescuentoAutomaticoPrp> MapearHistorialEjecucion(int idPeriodo, List<(DateTime Inicio, DateTime Fin)> periodos)
        {
            List<HistorialEjecucionDescuentoAutomaticoPrp> listaHistorial = [];

            foreach ((DateTime Inicio, DateTime Fin) in periodos)
            {
                listaHistorial.Add(new HistorialEjecucionDescuentoAutomaticoPrp
                {
                    HedIdPeriodo = idPeriodo,
                    HedFechaInicioPeriodo = Inicio,
                    HedFechaFinPeriodo = Fin,
                    HedIdEstadoHistorialEjecucion = (short)EnumEstadoHistorialEjecucion.Pendiente,
                });
            }

            return listaHistorial;
        }

        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>> ConsultarHistoricoReglas(RequestPaginarDatosHistorico request)
        {
            ResultadoPaginado<ResponseReglasHistorico> resultadoPaginado =
            await _repositorio.ConsultarHistoricoReglas(request);

            if (resultadoPaginado.ListaResultado.Count == 0)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
                {
                    Error = false,
                    Descripcion = "No se encontraron registros en el histórico.",
                    StatusCode = (int)HttpStatusCode.NoContent,
                    Mensaje = "Datos no encontrados."
                };
            }

            int numeroInicial = (resultadoPaginado.PaginaActual - 1) * resultadoPaginado.TamanioPagina;

            foreach (ResponseReglasHistorico item in resultadoPaginado.ListaResultado)
            {
                item.Numero = ++numeroInicial;
            }

            return new RespuestaGeneral<ResultadoPaginado<ResponseReglasHistorico>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                Descripcion = "Consulta exitosa.",
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron registros históricos."
            };           
        }

        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>> ConsultarReglasDescuento(RequestPaginarDatos request)
        {
            ResultadoPaginado<ResponseReglasDescuento> resultadoPaginado = await _repositorio.ConsultarReglasDescuento(request);

            if (resultadoPaginado.ListaResultado.Count == 0)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "No se encontraron reglas pendientes.",
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "Datos no encontrados."
                };
            }

            int numeroInicial = (resultadoPaginado.PaginaActual - 1) * resultadoPaginado.TamanioPagina;

            foreach (ResponseReglasDescuento item in resultadoPaginado.ListaResultado)
            {
                item.Numero = ++numeroInicial;
            }

            return new RespuestaGeneral<ResultadoPaginado<ResponseReglasDescuento>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                Descripcion = "Consulta exitosa.",
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se encontraron reglas pendientes."
            };
        }

        public async Task<RespuestaGeneral<bool>> ModificarEstadoRegla(RequestDecisionRegla request)
        {
            RespuestaGeneral<PeriodoEnviosDescuentoPrp> validacion = await ValidarExistePeriodo(request.IdPeriodo);

            if (validacion.Error)
            {
                return new RespuestaGeneral<bool>
                {
                    Error = true,
                    Resultado = false,
                    Descripcion = validacion.Descripcion,
                    StatusCode = validacion.StatusCode,
                    Mensaje = validacion.Mensaje
                };
            }

            PeriodoEnviosDescuentoPrp regla = validacion.Resultado!;

            if (request.Estado)
            {
                RespuestaGeneral<bool>? respuestaAdvertencia = await GestionarCancelacion(
                    request.ConfirmarAnulacion,
                    regla.PedFechaInicio,
                    regla.PedFechaFin,
                    [(int)EnumEstadoRangoDescuento.Aprobado],
                    regla.PedIdPeriodo
                );

                if (respuestaAdvertencia != null) return respuestaAdvertencia;
            }

            regla.PedIdEstado = (int)(request.Estado ? EnumEstadoRangoDescuento.Aprobado : EnumEstadoRangoDescuento.Rechazado);
            string mensajeExito = request.Estado ? "Regla aprobada correctamente." : "Regla rechazada correctamente.";

            if (!request.Estado)
            {
                regla.PedObservacion = request.Comentario;
            }

            regla.PedUsuarioModificacion = _utilidades.ObtenerUsuario();
            regla.PedFechaModificacion = _utilidades.ObtenerFechaColombia();

            await _repositorio.ModificarEstadoRegla(regla);

            if (!request.Estado)
            {
                await _repositorio.ActualizarHistorialPorReglaRechazada(regla.PedIdPeriodo);
            }

            await EnviarNotificacionReglas(false, request.Estado);

            return new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                Descripcion = mensajeExito,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Actualización exitosa"
            };
        }

        private async Task<RespuestaGeneral<PeriodoEnviosDescuentoPrp>> ValidarExistePeriodo(int idPeriodo)
        {
            PeriodoEnviosDescuentoPrp? periodo = await _repositorio.ObtenerPeriodoPorId(idPeriodo);

            if (periodo == null)
            {
                return new RespuestaGeneral<PeriodoEnviosDescuentoPrp>
                {
                    Resultado = null!,
                    Error = true,
                    Descripcion = "No se encuentra el registro del Período de Descuento",
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "No se encontro el registro"
                };
            }

            return new RespuestaGeneral<PeriodoEnviosDescuentoPrp>
            {
                Resultado = periodo,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Validacion exitosa"
            };

        }
        #endregion

        #region NotificacionUsuarios
        public async Task<RespuestaGeneral<bool>> VerificarCorreoUsuario()
        {
            NotificacionesUsuariosDescuentosPrp? usuarioExistente =
                await _repositorio.ConsultarUsuarioRedParametrizador(_utilidades.ObtenerUsuario());

            bool tieneCorreo = usuarioExistente != null && !string.IsNullOrEmpty(usuarioExistente.NudCorreo);
            return new RespuestaGeneral<bool>
            {
                Resultado = tieneCorreo,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = tieneCorreo ? "El usuario ya tiene un correo registrado." : "El usuario no tiene un correo registrado.",
                Descripcion = "Verificacion de correo exitosa"
            };
        }

        public async Task<RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>> ConsultarUsuariosNotificacion()
        {
            List<NotificacionesUsuariosDescuentosPrp> ListaConsultaRespuesta =
                await _repositorio.ConsultarListaUsuariosNotificacion();

            List<ResponseUsuarioNotificacionDescuento> ListaUsuarios = [.. ListaConsultaRespuesta.Select(x => new ResponseUsuarioNotificacionDescuento()
            {
                IdUsuarioNotificacion = x.NudIdNotificacionUsuario,
                Correo = x.NudCorreo
            })];

            return new RespuestaGeneral<List<ResponseUsuarioNotificacionDescuento>>
            {
                Resultado = ListaUsuarios,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Consulta exitosa",
                Descripcion = "Se consulto los usuarios a notificar"
            };
        }

        public async Task<RespuestaGeneral<bool>> CrearUsuariosNotificacion(RequestNotificacionesUsuariosDescuentos request)
        {
            RespuestaGeneral<bool>? validacion = ValidarRequestNotificacion(request);
            if (validacion != null) return validacion;

            return request.Parametrizador
             ? await RegistrarCorreoParametrizador(request)
             : await InsertarUsuariosNotificaciones(request);
        }

        private static RespuestaGeneral<bool>? ValidarRequestNotificacion(RequestNotificacionesUsuariosDescuentos request)
        {
            string mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(request.Correo))
                mensaje = "El correo es obligatorio.";

            List<string> correos = [.. (request.Correo ?? "").Split(',').Select(c => c.Trim()).Where(s => s != "")];

            if (mensaje == string.Empty && request.Parametrizador && correos.Count > 1)
                mensaje = "Para parametrizadores solo se permite un único correo.";

            if (mensaje == string.Empty && correos.Any(c => !c.EndsWith("@interrapidisimo.com", StringComparison.OrdinalIgnoreCase)))
                mensaje = "Uno o más correos no pertenecen al dominio @interrapidisimo.com.";

            if (mensaje == string.Empty) return null;

            return new RespuestaGeneral<bool>
            {
                Error = true,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Mensaje = mensaje
            };
        }

        private async Task<RespuestaGeneral<bool>> RegistrarCorreoParametrizador(RequestNotificacionesUsuariosDescuentos request)
        {
            string usuarioRed = _utilidades.ObtenerUsuario();
            DateTime fechaActual = _utilidades.ObtenerFechaColombia();
            string mensaje;
            string descripcion;

            NotificacionesUsuariosDescuentosPrp? usuarioPorCorreo =
                await _repositorio.ConsultarExisteCorreoParametrizador(request.Correo);

            if (usuarioPorCorreo != null)
            {
                usuarioPorCorreo.NudUsuarioRedCorreo = usuarioRed;
                usuarioPorCorreo.NudUsuarioActualizacion = usuarioRed;
                usuarioPorCorreo.NudFechaActualizacion = fechaActual;

                await _repositorio.ActualizarUsuarioRedParametrizador(usuarioPorCorreo);

                mensaje = "Usuario red actualizado exitosamente";
                descripcion = "Se actualizo el usuario de red del parametrizador";
            }
            else
            {
                NotificacionesUsuariosDescuentosPrp nuevoUsuario = new()
                {
                    NudCorreo = request.Correo,
                    NudUsuarioRedCorreo = usuarioRed,
                    NudUsuarioCreacion = usuarioRed,
                    NudFechaCreacion = fechaActual,
                };

                await _repositorio.CrearCorreoParametrizador(nuevoUsuario);

                mensaje = "Correo creado exitosamente";
                descripcion = "Se creo el correo del parametrizador";
            }

            return new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = mensaje,
                Descripcion = descripcion
            };
        }

        private async Task<RespuestaGeneral<bool>> InsertarUsuariosNotificaciones(RequestNotificacionesUsuariosDescuentos request)
        {
            List<string> listaCorreos = [];
            if (!string.IsNullOrWhiteSpace(request.Correo))
            {
                listaCorreos = [.. request.Correo
                    .Split(',')
                    .Select(c => c.Trim())
                    .Where(c => !string.IsNullOrWhiteSpace(c) && c.Contains('@'))
                    .Distinct(StringComparer.OrdinalIgnoreCase)];
            }

            RespuestaGeneral<bool>? validacion = ValidarInsertarUsuarioNotificaciones(request, listaCorreos);
            if (validacion != null)
            {
                return validacion;
            }

            //Se compara los correos existentes para eliminar los duplicados
            List<string> correosExistentes = await _repositorio.ConsultarCorreosExistentes(listaCorreos);
            HashSet<string> setCorreosExistentes = new(correosExistentes, StringComparer.OrdinalIgnoreCase);
            List<string> correosParaInsertar = [.. listaCorreos.Where(c => !setCorreosExistentes.Contains(c))];

            if (correosParaInsertar.Count == 0)
            {
                return new RespuestaGeneral<bool>
                {
                    Resultado = true,
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "No se insertaron nuevos usuarios. Todos los correos proporcionados ya existían.",
                    Descripcion = "Correos ya existentes"
                };
            }

            List<NotificacionesUsuariosDescuentosPrp> correosInsertar = [];

            foreach (string correo in correosParaInsertar)
            {
                correosInsertar.Add(new NotificacionesUsuariosDescuentosPrp
                {
                    NudCorreo = correo,
                    NudFechaCreacion = _utilidades.ObtenerFechaColombia(),
                    NudUsuarioCreacion = _utilidades.ObtenerUsuario()
                });
            }

            await _repositorio.InsertarUsuariosNotificaciones(correosInsertar);

            //Se guarda auditoria de los correos que se eliminaron
            await RegistrarAuditoriaUsuariosNotificaciones(EnumAccionAuditoria.Crear, correosParaInsertar);

            return new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se insertaron los correos a notificar correctamente.",
                Descripcion = "Se insertaron correos notificaciones"
            };
        }

        private static RespuestaGeneral<bool>? ValidarInsertarUsuarioNotificaciones(RequestNotificacionesUsuariosDescuentos request, List<string> listaCorreos)
        {
            if (string.IsNullOrWhiteSpace(request.Correo))
            {
                return new RespuestaGeneral<bool>
                {
                    Error = true,
                    Resultado = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "Correo es obligatorio",
                    Descripcion = "Faltan campos requeridos"
                };
            }

            if (listaCorreos.Count == 0)
            {
                return new RespuestaGeneral<bool>
                {
                    Error = true,
                    Resultado = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Mensaje = "No se proporcionaron correos válidos.",
                    Descripcion = "El listado de correos está vacío o no contiene entradas con formato válido."
                };
            }

            return null;
        }

        public async Task<RespuestaGeneral<bool>> EliminarUsuariosNotificacion(RequestEliminarUsuarioNotificacion request)
        {
            if (request.UsuariosNotificacion.Count == 0)
            {
                return new RespuestaGeneral<bool>
                {
                    Resultado = true,
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "No hay correos a eliminar",
                    Descripcion = "Lista de ids vacia"
                };
            }

            List<ushort> idsParaEliminar = [.. request.UsuariosNotificacion.Select(u => u.Id)];
            List<string> correosParaAuditoria = [.. request.UsuariosNotificacion.Select(u => u.Correo)];

            await _repositorio.EliminarUsuariosNotificacion(idsParaEliminar);

            //Se guarda auditoria de los correos que se eliminaron
            await RegistrarAuditoriaUsuariosNotificaciones(EnumAccionAuditoria.Eliminar, correosParaAuditoria);

            return new RespuestaGeneral<bool>
            {
                Resultado = true,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Se eliminaron usuarios notificacion correctamente.",
                Descripcion = "Eliminación correos completada."
            };
        }

        private async Task EnviarNotificacionReglas(bool creacionRegla, bool? estado = null)
        {
            try
            {
                // 1. Obtener los datos del correo
                RespuestaGeneral<List<ResponseMensajesNotificacion>>? respuestaDatosCorreo;
                respuestaDatosCorreo = await _integraciones.ConsultarEstructuraCorreo();

                if (respuestaDatosCorreo == null || respuestaDatosCorreo.Error || respuestaDatosCorreo.Resultado == null)
                {
                    string msgError = respuestaDatosCorreo?.Mensaje ?? "Respuesta nula del servicio";
                    throw new Exception($"El servicio de correos falló: {msgError}");
                }

                // 2. Determinar tipo de notificación y rol
                EnumNotificaciones enumABuscar = creacionRegla
                    ? EnumNotificaciones.CreacionReglasDescuento
                    : EnumNotificaciones.CambioEstadoReglasDescuento;

                bool esParametrizador = !creacionRegla;

                // 3. Obtener usuarios a notificar
                DicNotificaciones.Mensajes.TryGetValue(enumABuscar, out string? nombreMensajeCorreo);

                if (string.IsNullOrEmpty(nombreMensajeCorreo))
                {
                    throw new Exception($"No existe configuración de mensaje para el enum {enumABuscar}");
                }

                List<NotificacionesUsuariosDescuentosPrp> usuariosANotificar =
                    await _repositorio.ConsultarUsuariosANotificar(esParametrizador);

                if (usuariosANotificar == null || usuariosANotificar.Count == 0)
                {
                    throw new Exception($"No se encontraron usuarios para notificar.");
                }

                // 4. Buscar la configuración específica del mensaje
                ResponseMensajesNotificacion? datosNotificacionCorreo = respuestaDatosCorreo.Resultado
                    .FirstOrDefault(x => x.MSN_NombreMensajeSolicitud == nombreMensajeCorreo) ?? throw new Exception($"No se encontró la plantilla del mensaje '{nombreMensajeCorreo}' en la respuesta del servicio de correos.");

                // 5. Configuración general
                int idAplicacion = Convert.ToInt32(_configuration.GetRequiredSection("ServiciosExternos:IdAplicacionNotificacion").Value);
                string urlSitioLogin = _configuration.GetRequiredSection("Urls:SitioLogin").Value ?? "";

                // Generar lista de correos
                string listaCorreos = string.Join(",", usuariosANotificar
                                                        .Select(u => u.NudCorreo)
                                                        .Where(c => !string.IsNullOrEmpty(c))
                                                        .Distinct());

                List<string> parametrosParaCorreo = [];

                if (creacionRegla)
                {
                    parametrosParaCorreo.Add(urlSitioLogin);
                }
                else
                {
                    string decisionTexto = estado == true ? "aprobado" : "rechazado";
                    parametrosParaCorreo.Add(decisionTexto);
                    parametrosParaCorreo.Add(urlSitioLogin);
                }

                RequestDatosNotificacionUsuario datosNotificacion = new()
                {
                    Correo = listaCorreos,
                    IdAplicacion = idAplicacion,
                    NombreUsuario = "InterPayDescuentoAutomatico",
                    IdProcesoCorreo = datosNotificacionCorreo.PRO_IDProceso,
                    IdMensajeCorreo = datosNotificacionCorreo.MSN_IdMensajeSolicitud,
                    Parametros = parametrosParaCorreo
                };

                await _integraciones.NotificacionCorreoIndividual(datosNotificacion);
            }
            catch (Exception ex)
            {
                await RegistrarAuditoriaUsuariosNotificaciones(EnumAccionAuditoria.Notificar, ex: ex);
            }
        }

        private async Task RegistrarAuditoriaUsuariosNotificaciones(EnumAccionAuditoria accionAuditoria, List<string>? correosAfectados = null, Exception? ex = null)
        {
            DateTime fechaActual = _utilidades.ObtenerFechaColombia();
            string textoAuditoria;
            string? usuarioActual;

            if (accionAuditoria == EnumAccionAuditoria.Crear || accionAuditoria == EnumAccionAuditoria.Eliminar)
            {
                usuarioActual = _utilidades.ObtenerUsuario();
                string accion = accionAuditoria == EnumAccionAuditoria.Crear ? "creó" : "eliminó";
                string listaCorreos = string.Join(", ", correosAfectados ?? []);
                textoAuditoria = $"El usuario {usuarioActual} {accion} los siguientes correos: {listaCorreos}";
            }
            else
            {
                usuarioActual = null;
                string mensajeError = string.IsNullOrWhiteSpace(ex?.Message)
                    ? "No se pudo comunicar con servicio Notificaciones"
                    : ex.Message;

                textoAuditoria = $"Error: {mensajeError}";

                if (textoAuditoria.Length > 1000)
                {
                    textoAuditoria = string.Concat(textoAuditoria.AsSpan(0, 1000), "...");
                }
            }

            AuditoriaNotificacionesUsuariosPrp auditoria = new()
            {
                AnuIdAccion = (ushort)accionAuditoria,
                AnuTexto = textoAuditoria,
                AnuModificadoPor = usuarioActual,
                AnuFechaModificacion = fechaActual
            };

            await _repositorio.RegistrarAuditoriaUsuariosNotificaciones(auditoria);
        }
        #endregion
    }
}
