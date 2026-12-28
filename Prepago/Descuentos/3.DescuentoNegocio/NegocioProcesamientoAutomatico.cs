using _2.DescuentoContratoDatos.ModelosPrepago;
using _3.DescuentoNegocio.Interface;
using _4.DescuentoDatos.Interface;
using _6.DescuentoTransversal.Cache;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Interface;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net;

namespace _3.DescuentoNegocio
{
    public class NegocioProcesamientoAutomatico(IRepositorio _repositorio, IUtilidades _utilidades, IConfiguration _configuration, IIntegraciones _integraciones, IDescuentosCache _descuentosCache, IRedisCacheServicio _redisCacheServicio, IAwsParameterStoreService _awsParameterStore) : INegocioProcesamientoAutomatico
    {
        public async Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomaticoHoy()
        {
            DateTime fechaHoy = _utilidades.ObtenerFechaColombia();
            HistorialEjecucionDescuentoAutomaticoPrp? EjecucionDescuento = await _repositorio.ObtenerPeriodoEjecucion(fechaHoy, EnumEstadoHistorialEjecucion.Pendiente);
            return await EjecucionDescuentoAutomatico(fechaHoy, EjecucionDescuento);
        }
        public async Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomaticoPorFecha(DateTime fechaEjecucion, EnumEstadoHistorialEjecucion? estadoEjecucion = null)
        {
            EnumEstadoHistorialEjecucion estadoBusqueda = estadoEjecucion ?? EnumEstadoHistorialEjecucion.Pendiente;
            HistorialEjecucionDescuentoAutomaticoPrp? ejecucionDescuento = await _repositorio.ObtenerPeriodoEjecucion(fechaEjecucion, estadoBusqueda);
            return await EjecucionDescuentoAutomatico(fechaEjecucion, ejecucionDescuento);
        }

        private async Task<RespuestaGeneral<bool>> EjecucionDescuentoAutomatico(DateTime fechaEjecutar, HistorialEjecucionDescuentoAutomaticoPrp? ejecucionDescuento)
        {
            try
            {
                if (ejecucionDescuento == null)
                {
                    return new RespuestaGeneral<bool>()
                    {
                        Resultado = false,
                        Error = false,
                        Mensaje = string.Format("No se encontraron periodos para ejecutar de la fecha: {0}", fechaEjecutar),
                        Descripcion = string.Format("No se encontraron periodos para ejecutar de la fecha: {0}", fechaEjecutar),
                        StatusCode = (int)HttpStatusCode.NotFound
                    };
                }

                ejecucionDescuento.HedFechaInicioEjecucion = _utilidades.ObtenerFechaColombia();
                ejecucionDescuento.HedIdEstadoHistorialEjecucion = (short)EnumEstadoHistorialEjecucion.EnProceso;
                await _repositorio.ActualizarHistoricoEjecucionDescuentoAutomatico(ejecucionDescuento);

                List<RangoDetalle> detalleReglas = await _repositorio.ConsultarReglaDetallePorIdPeriodoAsync(ejecucionDescuento.HedIdPeriodo)
                    ?? throw new InvalidOperationException($"Error: No se encontraron rangos de descuento para el Período ID: {ejecucionDescuento.HedIdPeriodo}.");

                List<RangoDetalle> reglasOrdenadasPorDias = [.. detalleReglas.OrderBy(r => r.RangoHasta)];

                int paginaActual = 1;
                int tamanoLote = Convert.ToInt16(_configuration.GetRequiredSection("ProcesamientoAutomatico:CantidadRegistrosProcesamiento").Value);
                int totalClientesProcesados = 0;
                bool hayMasRegistros = true;

                while (hayMasRegistros)
                {
                    List<UsuarioConteoEnviosInterpay> listaUsuariosLote = await ConsultarUsuariosActivosInterpay(paginaActual, tamanoLote);

                    if (listaUsuariosLote == null || listaUsuariosLote.Count == 0)
                    {
                        if (paginaActual == 1)
                        {
                            return new RespuestaGeneral<bool>()
                            {
                                Resultado = false,
                                Error = false,
                                Mensaje = string.Format("No se encontraron usuarios Interpay para aplicar descuento de la fecha {0}", fechaEjecutar),
                                Descripcion = string.Format("No se encontraron usuarios Interpay para aplicar descuento de la fecha {0}", fechaEjecutar),
                                StatusCode = (int)HttpStatusCode.NotFound
                            };
                        }

                        hayMasRegistros = false;
                        break;
                    }

                    listaUsuariosLote = await ConsultarCantidadMontoUsuarios(
                        ejecucionDescuento.HedFechaInicioPeriodo,
                        ejecucionDescuento.HedFechaFinPeriodo.AddHours(23).AddMinutes(59),
                        listaUsuariosLote);

                    int procesadosEnEsteLote = await ProcesarGuardarDescuentosClientesAsync(
                        ejecucionDescuento,
                        listaUsuariosLote,
                        reglasOrdenadasPorDias);

                    totalClientesProcesados += procesadosEnEsteLote;
                    paginaActual++;
                }

                ejecucionDescuento.HedIdEstadoHistorialEjecucion = (short)EnumEstadoHistorialEjecucion.Procesado;
                ejecucionDescuento.HedRegistrosProcesados = totalClientesProcesados;
                ejecucionDescuento.HedFechaFinEjecucion = _utilidades.ObtenerFechaColombia();

                await _repositorio.ActualizarHistoricoEjecucionDescuentoAutomatico(ejecucionDescuento);

                return new RespuestaGeneral<bool>()
                {
                    Resultado = true,
                    Mensaje = $"Se aplicaron descuentos a {totalClientesProcesados} clientes",
                    Descripcion = $"Se aplicaron descuentos a {totalClientesProcesados} clientes",
                };
            }
            catch (Exception ex)
            {
                if (ejecucionDescuento != null)
                {
                    ejecucionDescuento.HedIdEstadoHistorialEjecucion = (short)EnumEstadoHistorialEjecucion.Fallido;
                    await _repositorio.ActualizarHistoricoEjecucionDescuentoAutomatico(ejecucionDescuento);
                }

                return new RespuestaGeneral<bool>()
                {
                    Error = true,
                    Mensaje = ex.Message,
                    Descripcion = string.Format("Error ejecutando proceso automatico ejecución: {0} \n Error: {1}", JsonConvert.SerializeObject(ejecucionDescuento), ex),
                    Resultado = false,
                    StatusCode = (int)HttpStatusCode.InternalServerError
                };
            }
        }

        private async Task<List<UsuarioConteoEnviosInterpay>> ConsultarUsuariosActivosInterpay(int numeroPagina, int tamanoPagina)
        {
            int registrosASaltar = (numeroPagina - 1) * tamanoPagina;
            DateTime fechaReferencia = _utilidades.ObtenerFechaColombia();

            List<PrepagoClientePrp> ListaUsuarios = await _repositorio.ConsultarUsuariosInterpayPaginado(registrosASaltar, tamanoPagina, fechaReferencia);

            if (ListaUsuarios == null)
            {
                return [];
            }

            return [.. ListaUsuarios.Select(x => new UsuarioConteoEnviosInterpay
            {
                IdPrepagoCliente = x.PpcIdPrepagoCliente,
                NumeroIdentificacion = x.PpcIdClienteNavigation?.CppNumeroDocumento ?? string.Empty,
                IdTipoIdentificacion = x.PpcIdClienteNavigation?.CppIdTipoDocumento ?? string.Empty,
                DiasActivo = (x.PpcIdClienteNavigation?.CppFechaCreacion - new DateTime()).GetValueOrDefault().Days,
                IdTipoPrepago = x.PpcIdTipoPrepago,
            })
            .Where(x=>x.NumeroIdentificacion != string.Empty)];
        }

        private async Task<List<UsuarioConteoEnviosInterpay>> ConsultarCantidadMontoUsuarios(DateTime fechaInicioPeriodo, DateTime fechaFinPeriodo, List<UsuarioConteoEnviosInterpay> listaUsuarios)
        {
            try
            {
                RequestConteoEnviosInterpay solicitudConteoUsuarios = new()
                {
                    FechaInicialPeriodo = fechaInicioPeriodo,
                    FechaFinalPeriodo = fechaFinPeriodo,
                    Usuarios = [.. listaUsuarios.Select(x => new UsuarioConteoEnviosInterpay()
                    {
                        IdPrepagoCliente = x.IdPrepagoCliente,
                        IdTipoIdentificacion = x.IdTipoIdentificacion,
                        NumeroIdentificacion = x.NumeroIdentificacion,
                        IdTipoPrepago = x.IdTipoPrepago
                    })]
                };

                Respuesta<List<UsuarioConteoEnviosInterpay>>? responseData = await SolicitarCantidadMontoUsuarios(solicitudConteoUsuarios);

                if (responseData?.Resultado != null)
                {
                    Dictionary<long, UsuarioConteoEnviosInterpay> resultadosIndexados = responseData.Resultado.ToDictionary(cliente => cliente.IdPrepagoCliente, cliente => cliente);

                    foreach (UsuarioConteoEnviosInterpay usuario in listaUsuarios)
                    {
                        if (resultadosIndexados.TryGetValue(usuario.IdPrepagoCliente, out UsuarioConteoEnviosInterpay? datosEncontrados))
                        {
                            usuario.Monto = datosEncontrados.Monto;
                            usuario.CantidadGuias = datosEncontrados.CantidadGuias;
                        }
                    }
                }

                return listaUsuarios;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error extrayendo conteo guías y valores de los usuarios", ex);
            }
        }

        private async Task<int> ProcesarGuardarDescuentosClientesAsync(HistorialEjecucionDescuentoAutomaticoPrp periodoEjecucion, List<UsuarioConteoEnviosInterpay> usuariosConteoMonto, List<RangoDetalle> reglasOrdenadasPorDias)
        {
            try
            {
                List<DescuentoInterPayPrp> descuentosAInsertar = [];

                foreach (UsuarioConteoEnviosInterpay usuario in usuariosConteoMonto)
                {
                    List<RangoDetalle> reglasAplicar = reglasOrdenadasPorDias;

                    RangoDetalle? rangoAplicable = reglasAplicar.Find(regla =>
                    {
                        return usuario.CantidadGuias >= regla.RangoDesde && usuario.CantidadGuias <= regla.RangoHasta;
                    });

                    if (rangoAplicable == null && reglasAplicar.Count != 0)
                    {
                        RangoDetalle ultimaRegla = reglasAplicar.Last();
                        bool esExcedente = usuario.CantidadGuias > ultimaRegla.RangoHasta;

                        if (esExcedente)
                        {
                            rangoAplicable = ultimaRegla;
                        }
                    }

                    if (rangoAplicable != null)
                    {
                        DescuentoInterPayPrp nuevoDescuento = new()
                        {
                            DipIdPrepagoCliente = usuario.IdPrepagoCliente,
                            DipIdRango = rangoAplicable.IdRango,
                            DipCantidadGuia = usuario.CantidadGuias,
                            DipMonto = usuario.Monto,
                            DipFecha = _utilidades.ObtenerFechaColombia(),
                            DipUsuarioCreacion = "EventBridgeInterPay",
                            DipIdTipoDescuento = (short)EnumTipoDescuento.Automático,
                            DipActa = string.Empty,
                        };
                        descuentosAInsertar.Add(nuevoDescuento);
                    }
                }

                await _repositorio.LimpiarDescuentosExistentes(usuariosConteoMonto, periodoEjecucion);
                await _repositorio.InsertarNuevosDescuentosAsync(descuentosAInsertar);
                await LimpiarDescuentosCacheClientes(usuariosConteoMonto);

                return descuentosAInsertar.Count;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error guardando los conteos y porcentajes calculados", ex);
            }
        }

        private async Task<Respuesta<List<UsuarioConteoEnviosInterpay>>?> SolicitarCantidadMontoUsuarios(RequestConteoEnviosInterpay SolicitudConteoUsuarios)
        {
            Console.WriteLine("[SOLICITARCANTIDADMONTOUSUARIOS]: INICIA COMUNICACION CON CUENTA ENVIOS");

            string urlServicio = _configuration.GetRequiredSection("ServiciosExternos:UrlCuentaEnviosCloud").Value + "CuentaEnvios/ContarEnviosInterpayLoteUsuarios";
            Console.WriteLine("[SOLICITARCANTIDADMONTOUSUARIOS]: URL CUENTA ENVIOS: " + urlServicio);

            Respuesta<List<UsuarioConteoEnviosInterpay>>? ResponseData = await _integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await _integraciones.SendRequestAsync<Respuesta<List<UsuarioConteoEnviosInterpay>>?>(
                    HttpMethod.Post,
                    urlServicio,
                    headers: new Dictionary<string, string>
                    {
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: SolicitudConteoUsuarios
                );
            });

            Console.WriteLine("[SOLICITARCANTIDADMONTOUSUARIOS]: FINALIZA COMUNICACION CON CUENTA ENVIOS");
            return ResponseData;
        }

        private async Task LimpiarDescuentosCacheClientes(List<UsuarioConteoEnviosInterpay> clientesProcesados)
        {
            List<Task> tareasLimpieza = [];

            foreach (UsuarioConteoEnviosInterpay cliente in clientesProcesados)
            {
                tareasLimpieza.Add(Task.Run(() =>
                {
                    try
                    {
                        EnumTipoPrepago tipoPrepago = (EnumTipoPrepago)cliente.IdTipoPrepago;

                        string cacheDescuento = _descuentosCache.CreateKey(
                            EnumLlavesCache.DescuentoUsuario,
                            cliente.NumeroIdentificacion,
                            cliente.IdTipoIdentificacion,
                            tipoPrepago.ToString());

                        _descuentosCache.ClearCache(cacheDescuento);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error borrando descuentos en cache para cliente {cliente.NumeroIdentificacion}: {ex.Message}");
                    }
                }));
            }

            await Task.WhenAll(tareasLimpieza);
        }

        public async Task<RespuestaGeneral<ResponseDescuentoBeneficio>> EvaluarDescuentosCliente(RequestEvaluarBeneficiosCliente request)
        {
            string llaveCache = $"Prepago:Descuentos:{request.TipoDocumento}:{request.NumeroDocumento}:{request.TipoPrepago}";

            ResponseDescuentoBeneficio? datosMaestrosEnCache = await _redisCacheServicio.ObtenerDatos<ResponseDescuentoBeneficio>(llaveCache);

            if (datosMaestrosEnCache != null)
            {
                ResponseDescuentoBeneficio respuestaFiltradaCache = FiltrarRespuestaPorConcepto(datosMaestrosEnCache, request.Concepto);

                return new RespuestaGeneral<ResponseDescuentoBeneficio>
                {
                    Resultado = respuestaFiltradaCache,
                    Descripcion = "Exitoso (Desde Caché)",
                    Error = false,
                    StatusCode = (int)HttpStatusCode.OK,
                    Mensaje = "Consulta ejecutada correctamente."
                };
            }

            PeriodoDescuento? periodoActual = await _repositorio.ConsultarPeriodoActualDescuento();

            if (periodoActual == null)
            {
                return GenerarRespuestaError("No se encontró un periodo de descuento automático activo.");
            }

            RequestConteoEnviosInterpay requestHttp = ConstruirRequestHttp(request, periodoActual);
            Respuesta<List<UsuarioConteoEnviosInterpay>>? respuestaEnvios = await SolicitarCantidadMontoUsuarios(requestHttp);

            if (respuestaEnvios == null || respuestaEnvios.Resultado == null || respuestaEnvios.Resultado.Count == 0)
            {
                return GenerarRespuestaError("Ocurrió un error al consultar el histórico de envíos del cliente.");
            }

            int cantidadGuiasRealizadas = respuestaEnvios.Resultado[0].CantidadGuias;

            List<RangoDescuento> rangosDisponibles = await _repositorio.ConsultarRangosPorPeriodo(periodoActual.IdPeriodo);

            rangosDisponibles = EvaluarYMarcarRangos(rangosDisponibles, cantidadGuiasRealizadas);

            int? enviosFaltantes = CalcularEnviosFaltantes(rangosDisponibles, cantidadGuiasRealizadas);

            ResponseDescuentoBeneficio respuestaMaestraFinal = new()
            {
                FechaInicioPeriodo = periodoActual.FechaInicioPeriodo,
                FechaFinPeriodo = periodoActual.FechaFinPeriodo,
                TotalEnviosRealizados = cantidadGuiasRealizadas,
                EnviosFaltantesSiguienteRango = enviosFaltantes,
                RangosDisponibles = rangosDisponibles   
            };

            string nombreParametroTTL = _configuration["ServiciosExternos:ParametroTiempoCacheRedis"] ?? string.Empty;

            if (string.IsNullOrEmpty(nombreParametroTTL))
            {
                throw new Exception("[EvaluarDescuentosCliente]: ERROR VARIABLES ENTORNO. Falta configuración de ParametroTiempoCacheRedis.");
            }

            string valorTtlSsm = await _awsParameterStore.GetParameterCacheAsync(nombreParametroTTL);

            if (string.IsNullOrEmpty(valorTtlSsm) || !int.TryParse(valorTtlSsm, out int horasEnCache))
            {
                throw new Exception($"[EvaluarDescuentosCliente]: No se pudo obtener o convertir a entero (int) el parámetro {nombreParametroTTL} desde AWS.");
            }

            TimeSpan tiempoVidaCache = TimeSpan.FromHours(horasEnCache);

            await _redisCacheServicio.GuardarDatos(llaveCache, respuestaMaestraFinal, tiempoVidaCache);

            ResponseDescuentoBeneficio respuestaFiltradaFinal = FiltrarRespuestaPorConcepto(respuestaMaestraFinal, request.Concepto);

            return new RespuestaGeneral<ResponseDescuentoBeneficio>
            {
                Resultado = respuestaFiltradaFinal,
                Descripcion = "Exitoso",
                Error = false,
                StatusCode = (int)HttpStatusCode.OK,
                Mensaje = "Consulta ejecutada correctamente."
            };
        }

        private static ResponseDescuentoBeneficio FiltrarRespuestaPorConcepto(ResponseDescuentoBeneficio datosMaestros, EnumConceptoDescuento conceptoRequerido)
        {
            int idConcepto = (int)conceptoRequerido;
            int totalEnvios = datosMaestros.TotalEnviosRealizados;

            List<RangoDescuento> rangosFiltrados = [.. datosMaestros.RangosDisponibles
                .Select(r => new RangoDescuento
                {
                    IdRango = r.IdRango,
                    EnviosRequeridosMinimos = r.EnviosRequeridosMinimos,
                    EnviosRequeridosMaximos = r.EnviosRequeridosMaximos,
                    Cumplido = r.Cumplido,
                    Conceptos = [.. r.Conceptos.Where(c => c.IdConcepto == idConcepto)]
                })
                .Where(r => r.Conceptos.Count > 0)
                .OrderBy(r => r.EnviosRequeridosMinimos)];


            int? enviosFaltantes = CalcularEnviosFaltantes(rangosFiltrados, totalEnvios);
            int? siguienteDescuento = null;

            if (enviosFaltantes != null)
            {
                RangoDescuento? siguienteRango = rangosFiltrados.FirstOrDefault(r => r.EnviosRequeridosMinimos > totalEnvios);
                ConceptoDescuentoDto? conceptoSiguiente = siguienteRango?.Conceptos.FirstOrDefault();

                if (conceptoSiguiente != null)
                {
                    siguienteDescuento = (int)conceptoSiguiente.PorcentajeDescuento;
                }
            }

            return new ResponseDescuentoBeneficio
            {
                FechaInicioPeriodo = datosMaestros.FechaInicioPeriodo,
                FechaFinPeriodo = datosMaestros.FechaFinPeriodo,
                TotalEnviosRealizados = totalEnvios,
                EnviosFaltantesSiguienteRango = enviosFaltantes,
                SiguienteDescuento = siguienteDescuento,
                RangosDisponibles = rangosFiltrados
            };
        }

        private static RequestConteoEnviosInterpay ConstruirRequestHttp(RequestDatosUsuario request, PeriodoDescuento periodo)
        {
            List<UsuarioConteoEnviosInterpay> listaUsuarios =
            [
                new()
                {
                    NumeroIdentificacion = request.NumeroDocumento!,
                    IdTipoIdentificacion = request.TipoDocumento.ToString(),
                    IdTipoPrepago = (long)request.TipoPrepago,
                    IdPrepagoCliente = 0
                }
            ];

            return new RequestConteoEnviosInterpay
            {
                FechaInicialPeriodo = periodo.FechaInicioPeriodo,
                FechaFinalPeriodo = periodo.FechaFinPeriodo,
                Usuarios = listaUsuarios
            };
        }

        private static List<RangoDescuento> EvaluarYMarcarRangos(List<RangoDescuento> rangos, int totalEnvios)
        {
            List<RangoDescuento> rangosEvaluados = [];

            foreach (RangoDescuento rango in rangos)
            {
                bool cumpleRango = totalEnvios >= rango.EnviosRequeridosMinimos && totalEnvios <= rango.EnviosRequeridosMaximos;

                rangosEvaluados.Add(new RangoDescuento
                {
                    IdRango = rango.IdRango,
                    EnviosRequeridosMinimos = rango.EnviosRequeridosMinimos,
                    EnviosRequeridosMaximos = rango.EnviosRequeridosMaximos,
                    Conceptos = rango.Conceptos,
                    Cumplido = cumpleRango
                });
            }

            return rangosEvaluados;
        }

        private static int? CalcularEnviosFaltantes(List<RangoDescuento> rangos, int totalEnvios)
        {
            RangoDescuento? siguienteRango = rangos
                .OrderBy(r => r.EnviosRequeridosMinimos)
                .FirstOrDefault(r => r.EnviosRequeridosMinimos > totalEnvios);

            if (siguienteRango == null)
            {
                return null;
            }

            return siguienteRango.EnviosRequeridosMinimos - totalEnvios;
        }

        private static RespuestaGeneral<ResponseDescuentoBeneficio> GenerarRespuestaError(string mensaje)
        {
            return new RespuestaGeneral<ResponseDescuentoBeneficio>
            {
                Resultado = null!,
                Error = true,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Mensaje = mensaje
            };
        }
    }
}
