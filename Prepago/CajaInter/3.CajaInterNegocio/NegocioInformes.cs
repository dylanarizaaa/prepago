using _2.CajaInterContratosDatos.ModelosPrepago;
using _3.CajaInterNegocio.Interface;
using _4.CajaInterDatos.Interface;
using _6.CajaInterTransversal.Entidades;
using _6.CajaInterTransversal.Entidades.Request;
using _6.CajaInterTransversal.Entidades.Response;
using _6.CajaInterTransversal.Enumerables;
using _6.CajaInterTransversal.Generico;
using _6.CajaInterTransversal.Interface;
using _6.CajaInterTransversal.Reportes;
using _6.CajaInterTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using NPOI.SS.Formula.Functions;
using System;
using System.Net;
using System.Text.Json;

namespace _3.CajaInterNegocio
{
    public class NegocioInformes(IRepositorioInformes repositorio, IIntegraciones integraciones, IConfiguration configuration, IUtilidades utilidades, IReportesInformes reportesInformes, IServicioExcel servicioExcel, IServicioCorreoUsuario servicioCorreoUsuario) : INegocioInformes
    {
        // Limita la carga sobre CuentaEnvios: se hace una consulta por cliente y rango de fechas
        private const int MaximoConsultasSimultaneas = 5;

        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>> ObtenerInformeDescuentoCliente(RequestInformeDescuentoCliente requestInforme)
        {
            RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>? validacion = await ValidarRequestInforme(requestInforme);
            if (validacion != null)
            {
                return validacion;
            }

            ResultadoPaginado<ResponseInformeDescuentoCliente> resultadoPaginado = await repositorio.ObtenerInformeDescuentoCliente(requestInforme);
            (DateTime Inicio, DateTime Fin)? rangoAutomatico = requestInforme.TipoDescuento == EnumTipoDescuento.Automático
                ? await CalcularRangoAutomaticoAsync(requestInforme.FechaFinal)
                : null;
            await AsignarMovilizadosAsync(resultadoPaginado.ListaResultado, rangoAutomatico);
            if (resultadoPaginado.ListaResultado.Count == 0)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
                {
                    Resultado = resultadoPaginado,
                    Error = false,
                    Descripcion = "No se encontraron descuentos aplicados con los filtros especificados.",
                    Mensaje = "Sin resultados.",
                    StatusCode = (int)HttpStatusCode.NoContent
                };
            }

            return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
            {
                Resultado = resultadoPaginado,
                Error = false,
                Descripcion = "Consulta exitosa.",
                Mensaje = "Se encontraron descuentos aplicados.",
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        /// <summary>
        /// Rango de fechas del descuento automático. Lo comparten la consulta en pantalla y el reporte
        /// detallado para que ambos cuenten las mismas guías.
        /// </summary>
        private async Task<(DateTime Inicio, DateTime Fin)> CalcularRangoAutomaticoAsync(DateTime fechaFinal)
        {
            ResponseConsultarUltimaFecha? ultimaFecha = await repositorio.ObtenerUltimaFechaHistorialBusqueda(fechaFinal);
            return (fechaFinal, ultimaFecha?.UltimaFecha ?? DateTime.Now);
        }

        /// <summary>
        /// Asigna a cada registro la cantidad de guías que muestra el reporte detallado.
        /// Con <paramref name="rangoAutomatico"/> todos se cuentan en ese rango; si es null (personalizado)
        /// se usan las fechas propias de cada registro, sin inferirlas del historial.
        /// </summary>
        private async Task AsignarMovilizadosAsync(List<ResponseInformeDescuentoCliente> items, (DateTime Inicio, DateTime Fin)? rangoAutomatico)
        {
            var grupos = items
                .Where(item => !string.IsNullOrWhiteSpace(item.NumeroDocumento))
                .GroupBy(item => (
                    Cedula: item.NumeroDocumento.Trim(),
                    Inicio: rangoAutomatico?.Inicio ?? item.FechaInicialDescuento,
                    Fin: rangoAutomatico?.Fin ?? item.FechaFinalDescuento))
                .ToList();

            ParallelOptions opciones = new() { MaxDegreeOfParallelism = MaximoConsultasSimultaneas };

            await Parallel.ForEachAsync(grupos, opciones, async (grupo, _) =>
            {
                int cantidad = await ContarGuiasReporteAsync(grupo.Key.Cedula, grupo.Key.Inicio, grupo.Key.Fin);

                foreach (ResponseInformeDescuentoCliente item in grupo)
                {
                    item.MovilizadosInterPay = cantidad;
                }
            });
        }

        /// <summary>
        /// Total de guías según el mismo servicio del reporte detallado. Se pide una página de un registro
        /// porque solo se necesita TotalRegistros.
        /// </summary>
        private async Task<int> ContarGuiasReporteAsync(string cedula, DateTime inicio, DateTime fin)
        {
            RequestDetalladoVentasDescuento solicitud = new()
            {
                Cedula = cedula,
                FechaInicio = inicio,
                FechaFin = fin,
                Pagina = 1,
                CantidadRegistros = 1
            };

            Respuesta<List<ResponseInformeDetalladoVentasDescuento>>? respuesta =
                await SolicitarInformeDetalladoVentasDescuento(solicitud, null, paginar: true);

            return respuesta is { OperacionExitosa: true }
                ? respuesta.Resultado?.FirstOrDefault()?.TotalRegistros ?? 0
                : 0;
        }

        private async Task<bool> ValidacionCedula(RequestDetalladoVentasDescuento request)
        {
            if (string.IsNullOrWhiteSpace(request.Cedula))
            {
                request.Cedula = null;
                return false;
            }

            request.Cedula = request.Cedula.Trim();
            PrepagoClientePrp? clientePrepago = await repositorio.ObtenerPrepagoClientePorCedula(request.Cedula);
            return clientePrepago == null;
        }

        private async Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>?> ValidarRequestInforme(RequestInformeDescuentoCliente requestInforme)
        {
            if (requestInforme.TipoDescuento != EnumTipoDescuento.Personalizado && requestInforme.TipoDescuento != EnumTipoDescuento.Automático)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "El tipo de descuento debe ser 1 (personalizado) o 2 (automático).",
                    Mensaje = "Parámetros inválidos.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            if (requestInforme.FechaInicio.Date > requestInforme.FechaFinal.Date)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "La fecha de inicio no puede ser mayor que la fecha final.",
                    Mensaje = "Parámetros inválidos.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            if (string.IsNullOrWhiteSpace(requestInforme.Cedula))
            {
                requestInforme.Cedula = null;
                return null;
            }

            requestInforme.Cedula = requestInforme.Cedula.Trim();
            PrepagoClientePrp? clientePrepago = await repositorio.ObtenerPrepagoClientePorCedula(requestInforme.Cedula);
            if (clientePrepago == null)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDescuentoCliente>>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "El cliente no existe en la base de prepago.",
                    Mensaje = "Cliente no encontrado.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            return null;
        }

        public async Task<RespuestaGeneral<List<string>>> ObtenerGuiasPagadasInterPay(RequestDetalladoVentasDescuento request)
        {
            if (request == null || request.FechaInicio == default || request.FechaFin == default)
            {
                return new RespuestaGeneral<List<string>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "Debe especificar fecha inicio y fecha fin.",
                    Mensaje = "Parámetros inválidos.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            if (request.FechaFin.Date < request.FechaInicio.Date)
            {
                return new RespuestaGeneral<List<string>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "La fecha fin no puede ser menor que la fecha inicio.",
                    Mensaje = "Rango de fechas inválido.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            if (await ValidacionCedula(request))
            {
                return new RespuestaGeneral<List<string>>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "El cliente no existe en la base de prepago.",
                    Mensaje = "Cliente no encontrado.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            List<string> guias = await repositorio.ObtenerGuiasPagadasInterPay(request);

            if (guias.Count == 0)
            {
                return new RespuestaGeneral<List<string>>
                {
                    Resultado = guias,
                    Error = false,
                    Descripcion = "Aún no hay datos para visualizar.",
                    Mensaje = "Guías no encontradas.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            return new RespuestaGeneral<List<string>>
            {
                Resultado = guias,
                Error = false,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public async Task<RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>> ObtenerDetalladoVentasDescuento(RequestDetalladoVentasDescuento request)
        {
            if (request == null || request.FechaInicio == default || request.FechaFin == default)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "Debe seleccionar fecha inicio y fecha fin para consultar el informe.",
                    Mensaje = "Filtros requeridos.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            if (request.FechaFin.Date < request.FechaInicio.Date)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "La fecha fin no puede ser menor que la fecha inicio.",
                    Mensaje = "Rango de fechas inválido.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            if (await ValidacionCedula(request))
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "El cliente no existe en la base de prepago.",
                    Mensaje = "Cliente no encontrado.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            Respuesta<List<ResponseInformeDetalladoVentasDescuento>>? respuestaCuentaEnvios = await SolicitarInformeDetalladoVentasDescuento(request, null, paginar: true);

            if (respuestaCuentaEnvios == null)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "No fue posible comunicarse con Cuenta Envíos.",
                    Mensaje = "Error consultando Cuenta Envíos.",
                    StatusCode = (int)HttpStatusCode.BadGateway
                };
            }

            if (!respuestaCuentaEnvios.OperacionExitosa)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = respuestaCuentaEnvios.Mensaje,
                    Descripcion = respuestaCuentaEnvios.Errores != null && respuestaCuentaEnvios.Errores.Count > 0
                        ? string.Join(", ", respuestaCuentaEnvios.Errores)
                        : null,
                    StatusCode = (int)HttpStatusCode.BadGateway
                };
            }

            List<ResponseInformeDetalladoVentasDescuento> registros = respuestaCuentaEnvios.Resultado ?? [];
            int totalRegistros = registros.Count == 0
                ? 0
                : registros[0].TotalRegistros > 0 ? registros[0].TotalRegistros : registros.Count;

            if (totalRegistros == 0)
            {
                return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
                {
                    Resultado = ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>.CrearPaginado(
                        new List<ResponseInformeDetalladoVentasDescuento>(),
                        request.Pagina,
                        request.CantidadRegistros,
                        0),
                    Error = false,
                    Descripcion = "Aún no hay datos para visualizar.",
                    Mensaje = "Guías no encontradas.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            return new RespuestaGeneral<ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>>
            {
                Resultado = ResultadoPaginado<ResponseInformeDetalladoVentasDescuento>.CrearPaginado(
                    registros,
                    request.Pagina,
                    request.CantidadRegistros,
                    totalRegistros),
                Error = false,
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        public async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> ObtenerInformeDescuento(RequestObtenerInformeDescuento request)
        {
            if (request.FechaFinal.Date < request.FechaInicio.Date)
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Rango de fechas inválido.",
                    Descripcion = "La fecha final no puede ser menor que la fecha inicio.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            string usuario = utilidades.ObtenerUsuario();
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Usuario no identificado.",
                    Descripcion = "No se pudo obtener el usuario autenticado para la operación.",
                    StatusCode = (int)HttpStatusCode.Unauthorized
                };
            };

            string? correo = await servicioCorreoUsuario.ObtenerCorreo();
            if (string.IsNullOrWhiteSpace(correo))
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Usuario sin correo.",
                    Descripcion = "El usuario no tiene correo asignado para enviar el informe.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
            if(request.FechaInicioUsuario != null && request.FechaFinalUsuario != null)
            {
                if(request.FechaInicioUsuario > request.FechaFinalUsuario)
                {
                    return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                    {
                        Resultado = null,
                        Error = true,
                        Mensaje = "Rango de fechas inválido.",
                        Descripcion = "La fecha final no puede ser menor que la fecha inicio.",
                        StatusCode = (int)HttpStatusCode.BadRequest
                    };
                }
            }

            return await InformeDescuento(request, usuario, correo);
        }

        private async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> InformeDescuento(RequestObtenerInformeDescuento request, string usuario, string correo)
        {
            EnumTipoInformeDescuento tipoInforme = request.TipoInforme;

            if (tipoInforme == EnumTipoInformeDescuento.InformeVentas || (tipoInforme == EnumTipoInformeDescuento.InformeDetalleDescuentoCliente && request.Cedula != null) )
            {
                return await EnviarInformeVentasDescuento(request, usuario, correo);
            }

            if (tipoInforme == EnumTipoInformeDescuento.InformeDescuentoCliente)
            {
                return await EnviarInformeDescuentoCliente(request, usuario, correo);
            }

            return new RespuestaGeneral<ResponseObtenerInformeDescuento>
            {
                Resultado = null,
                Error = true,
                Mensaje = "Tipo de informe incorrecto",
                Descripcion = "Tipo de informe no encontrado",
                StatusCode = (int)HttpStatusCode.BadRequest
            };

        }

        private async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> EnviarInformeVentasDescuento(RequestObtenerInformeDescuento request, string usuario, string correo)
        {
            EnumTipoInformeDescuento tipoInforme = request.TipoInforme;

            string? cedulaNormalizada = string.IsNullOrWhiteSpace(request.Cedula) ? null: request.Cedula.Trim();

            RequestDetalladoVentasDescuento solicitud = new RequestDetalladoVentasDescuento
            {
                Cedula = cedulaNormalizada
            };

            switch (request.TipoInforme)
            {
                case EnumTipoInformeDescuento.InformeVentas:
                    solicitud.FechaInicio = request.FechaInicio;
                    solicitud.FechaFin = request.FechaFinal;
                    break;

                case EnumTipoInformeDescuento.InformeDetalleDescuentoCliente:
                    if (request.TipoDescuento == EnumTipoDescuento.Automático)
                    {
                        (solicitud.FechaInicio, solicitud.FechaFin) = await CalcularRangoAutomaticoAsync(request.FechaFinal);
                    }
                    else
                    {
                        solicitud.FechaInicio = request.FechaInicioUsuario ?? request.FechaInicio;
                        solicitud.FechaFin = request.FechaFinalUsuario ?? request.FechaFinal;
                    }
                    break;
            }
            Respuesta<List<ResponseInformeDetalladoVentasDescuento>>? respuesta = await SolicitarInformeDetalladoVentasDescuento(solicitud, null);
            List<ResponseInformeDetalladoVentasDescuento> registros = respuesta is { OperacionExitosa: true, Resultado: not null } ? respuesta.Resultado : [];

            string prefijo = $"InformeDetalladoVentas_{request.FechaInicio:yyyyMMdd}_{request.FechaFinal:yyyyMMdd}_";
            return await ExportarRegistrosInformeVentas(request, usuario, correo, registros, prefijo);
        }

        private async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> ExportarRegistrosInformeVentas(RequestObtenerInformeDescuento request, string usuario, string correo, List<ResponseInformeDetalladoVentasDescuento> registros, string prefijo)
        {
            if (registros.Count == 0)
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Informe sin datos.",
                    Descripcion = "No se obtuvieron registros desde Cuenta Envíos.",
                    StatusCode = (int)HttpStatusCode.NotFound
                };
            }

            byte[] archivoExcel = reportesInformes.Generar(EnumTipoReporteInformeExcel.InformeDetalladoVentasDescuento, registros, request.FechaInicio, request.FechaFinal, usuario);
            
            string claveS3 = await servicioExcel.SubirArchivoExcelAsync(archivoExcel, prefijo);
            string urlFirmada = await integraciones.GenerarUrlFirmadaCloudFront(claveS3);
            await EnviarNotificacionInformeDescuentos(usuario, correo, urlFirmada);
            return CrearRespuestaExportacionExitosa(urlFirmada, prefijo, usuario, correo, true);
        }

        public async Task<List<ResponseInformeDetalladoVentasDescuento>> ObtenerInformeDetalladoVentasDescuentoCompleto(RequestObtenerInformeDescuento request, List<string> guias)
        {
            if (guias.Count == 0)
            {
                return [];
            }

            RequestDetalladoVentasDescuento solicitud = new()
            {
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFinal
            };

            Respuesta<List<ResponseInformeDetalladoVentasDescuento>>? respuesta = await SolicitarInformeDetalladoVentasDescuento(solicitud, guias);

            if (respuesta == null || !respuesta.OperacionExitosa)
            {
                return [];
            }

            return CompletarGuiasConRespuestaCuentaEnvios(guias, respuesta.Resultado);
        }

        private static List<ResponseInformeDetalladoVentasDescuento> CompletarGuiasConRespuestaCuentaEnvios(
            List<string> guiasSolicitadas,
            List<ResponseInformeDetalladoVentasDescuento>? registrosCuentaEnvios)
        {
            Dictionary<string, List<ResponseInformeDetalladoVentasDescuento>> registrosPorGuia =
                (registrosCuentaEnvios ?? [])
                    .Where(registro => !string.IsNullOrWhiteSpace(registro.Guia))
                    .GroupBy(registro => registro.Guia.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(grupo => grupo.Key, grupo => grupo.ToList(), StringComparer.OrdinalIgnoreCase);

            List<ResponseInformeDetalladoVentasDescuento> resultado = [];

            foreach (string guia in guiasSolicitadas)
            {
                if (registrosPorGuia.TryGetValue(guia.Trim(), out List<ResponseInformeDetalladoVentasDescuento>? registros))
                {
                    resultado.AddRange(registros);
                    continue;
                }

                resultado.Add(new ResponseInformeDetalladoVentasDescuento { Guia = guia });
            }

            return resultado;
        }

        private RespuestaGeneral<ResponseObtenerInformeDescuento> CrearRespuestaExportacionExitosa(string url, string prefijoNombreArchivo, string usuario, string correoDestinatario, bool correoEnviado)
        {
            int horasExpiracion = int.TryParse(Environment.GetEnvironmentVariable("TiempoExpiracionExcel"), out int horas)
                ? horas
                : 1;

            return new RespuestaGeneral<ResponseObtenerInformeDescuento>
            {
                Resultado = new ResponseObtenerInformeDescuento
                {
                    UrlDescarga = url,
                    NombreArchivo = $"{prefijoNombreArchivo}{DateTime.Now:yyyyMMddHHmmss}.xlsx",
                    FechaExpiracionUtc = DateTime.UtcNow.AddHours(horasExpiracion),
                    CorreoDestinatario = correoDestinatario,
                    CorreoEnviado = correoEnviado
                },
                Error = false,
                Mensaje = correoEnviado ? "Exportación exitosa." : "Exportación exitosa. No fue posible enviar el correo de notificación.",
                Descripcion = correoEnviado
                    ? "Se generó el archivo y se envió al correo registrado del usuario."
                    : "Se generó el archivo, pero no se pudo notificar por correo.",
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        private async Task<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?> SolicitarInformeDetalladoVentasDescuento(RequestDetalladoVentasDescuento request, List<string>? guias, bool paginar = false)
        {
            string urlServicio = configuration.GetRequiredSection("ServiciosExternos:UrlCuentaEnviosCloud").Value
                + "CuentaEnvios/ObtenerInformeDetalladoVentasDescuentos";

            RequestInformeDetalladoCuentaEnvios requestCuentaEnvios = guias is { Count: > 0 } ? new RequestInformeDetalladoCuentaEnvios { Guias = guias } : new RequestInformeDetalladoCuentaEnvios
                {
                    FechaInicio = request.FechaInicio,
                    FechaFin = request.FechaFin,
                    Cedula = string.IsNullOrWhiteSpace(request.Cedula) ? null : request.Cedula.Trim()
                };

            if (paginar)
            {
                requestCuentaEnvios.Pagina = request.Pagina;
                requestCuentaEnvios.TamanoPagina = request.CantidadRegistros;
            }

            return await integraciones.SolicitarTokenKeycloak(async (token) =>
            {
                return await integraciones.SendRequestAsync<Respuesta<List<ResponseInformeDetalladoVentasDescuento>>?>(
                    HttpMethod.Post,
                    urlServicio,
                    headers: new Dictionary<string, string>
                    {
                        { "Authorization", $"Bearer {token}" }
                    },
                    content: requestCuentaEnvios
                );
            });
        }

        public async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> EnviarInformeDescuentoCliente(RequestEnviarInformeDescuentoCliente request)
        {
            if (request.FechaFinal.Date < request.FechaInicio.Date)
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Rango de fechas inválido.",
                    Descripcion = "La fecha final no puede ser menor que la fecha inicio.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

             string usuario = utilidades.ObtenerUsuario();
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Usuario no identificado.",
                    Descripcion = "No se pudo obtener el usuario autenticado para la operación.",
                    StatusCode = (int)HttpStatusCode.Unauthorized
                };
            }

            string? correo = await servicioCorreoUsuario.ObtenerCorreo();
            if (string.IsNullOrWhiteSpace(correo))
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = true,
                    Mensaje = "Usuario sin correo.",
                    Descripcion = "El usuario no tiene correo asignado para enviar el informe.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            RequestObtenerInformeDescuento requestDatos = new()
            {
                FechaInicio = request.FechaInicio,
                FechaFinal = request.FechaFinal,
                Cedula = request.Cedula
            };

            return await EnviarInformeDescuentoCliente(requestDatos, usuario, correo);
        }

        private async Task<RespuestaGeneral<ResponseObtenerInformeDescuento>> EnviarInformeDescuentoCliente(RequestObtenerInformeDescuento request, string usuario, string correo)
        {
            (DateTime Inicio, DateTime Fin)? rangoAutomatico = request.TipoDescuento == EnumTipoDescuento.Automático
                ? await CalcularRangoAutomaticoAsync(request.FechaFinal)
                : null;

            RequestObtenerInformeDescuento consultaRequest = new()
            {
                FechaInicio = rangoAutomatico?.Inicio ?? request.FechaInicio,
                FechaFinal = rangoAutomatico?.Fin ?? request.FechaFinal,
                TipoInforme = request.TipoInforme,
                TipoDescuento = request.TipoDescuento,
                Guias = request.Guias,
                Cedula = request.Cedula
            };

            List<ResponseInformeDescuentoCliente> registros = await repositorio.ObtenerInformeDescuentoClienteSinPaginar(consultaRequest);

            if (registros is null || registros.Count == 0)
            {
                return new RespuestaGeneral<ResponseObtenerInformeDescuento>
                {
                    Resultado = null,
                    Error = false,
                    Descripcion = "No se encontraron descuentos aplicados con los filtros especificados.",
                    Mensaje = "Sin resultados.",
                    StatusCode = (int)HttpStatusCode.NoContent
                };
            }

            // Sin tipo de descuento se conserva la cantidad que trae la vista
            if (request.TipoDescuento is EnumTipoDescuento.Automático or EnumTipoDescuento.Personalizado)
            {
                await AsignarMovilizadosAsync(registros, rangoAutomatico);
            }

            if (rangoAutomatico is { } rango)
            {
                foreach (ResponseInformeDescuentoCliente registro in registros)
                {
                    registro.FechaInicialDescuento = rango.Inicio;
                    registro.FechaFinalDescuento = rango.Fin;
                }
            }

            string prefijo = $"InformeDescuentoCliente_{request.FechaInicio:yyyyMMdd}_{request.FechaFinal:yyyyMMdd}_";
            string urlFirmada = await GenerarYSubirReporteAsync<ResponseInformeDescuentoCliente>(request, registros, prefijo, usuario);

            await EnviarNotificacionInformeDescuentos(usuario, correo, urlFirmada);

            return CrearRespuestaExportacionExitosa(urlFirmada, prefijo, usuario, correo, true);


        }

        private async Task<string> GenerarYSubirReporteAsync<TRegistro>(RequestObtenerInformeDescuento request, List<TRegistro> registros, string prefijo, string usuario)
        {

            byte[] archivoExcel = reportesInformes.Generar(EnumTipoReporteInformeExcel.InformeDescuentoCliente, registros, request.FechaInicio, request.FechaFinal, usuario);
            string claveS3 = await servicioExcel.SubirArchivoExcelAsync(archivoExcel, prefijo);
            return await integraciones.GenerarUrlFirmadaCloudFront(claveS3);
        }

        public async Task<RespuestaGeneral<List<ResponsePeriodoProcesado>>> ObtenerPeriodosDescuento(int anio)
        {
            if (anio <= 0)
            {
                return new RespuestaGeneral<List<ResponsePeriodoProcesado>>
                {
                    Resultado = null,
                    Error = true,
                    Descripcion = "Debe especificar un año válido para consultar los periodos.",
                    Mensaje = "Parámetros inválidos.",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }

            List<ResponsePeriodoProcesado> periodos = await repositorio.ObtenerPeriodosDescuento(anio);

            if (periodos.Count == 0)
            {
                return new RespuestaGeneral<List<ResponsePeriodoProcesado>>
                {
                    Resultado = periodos,
                    Error = false,
                    Descripcion = "No se encontraron periodos procesados.",
                    Mensaje = "Sin resultados.",
                    StatusCode = (int)HttpStatusCode.NoContent
                };
            }

            return new RespuestaGeneral<List<ResponsePeriodoProcesado>>
            {
                Resultado = periodos,
                Error = false,
                Descripcion = "Consulta exitosa.",
                Mensaje = "Se encontraron periodos procesados.",
                StatusCode = (int)HttpStatusCode.OK
            };
        }

        private async Task EnviarNotificacionInformeDescuentos(string nombreUsuario, string correoDestinatario, string urlFirmadaDescarga)
        {
            string urlImagenCabecera = $"{(configuration.GetRequiredSection("ServiciosExternos:UrlCloudFrontImg").Value ?? string.Empty).TrimEnd('/')}/images/header.png";
            int idAplicacion = Convert.ToInt32(configuration.GetRequiredSection("ServiciosExternos:IdAplicacionNotificacion").Value);

            RespuestaGeneral<List<ResponseMensajesNotificacion>>? respuestaDatosCorreo = await integraciones.ConsultarEstructuraCorreo();

            if (respuestaDatosCorreo == null || respuestaDatosCorreo.Error || respuestaDatosCorreo.Resultado == null)
            {
                string mensajeError = respuestaDatosCorreo?.Mensaje ?? "Respuesta nula al consultar la estructura de correos.";
                throw new Exception($"Error en el servicio de notificaciones: {mensajeError}");
            }

            ResponseMensajesNotificacion? plantillaCorreo = respuestaDatosCorreo.Resultado
                .FirstOrDefault(plantilla => plantilla.MSN_NombreMensajeSolicitud == PlantillasCorreoConstantes.InformeDescuentosInterPay)
                ?? throw new Exception($"No se encontró la plantilla del mensaje '{PlantillasCorreoConstantes.InformeDescuentosInterPay}' en la respuesta del servicio.");

            List<string> parametrosParaCorreo = [urlImagenCabecera, nombreUsuario, urlFirmadaDescarga];

            RequestDatosNotificacionUsuario datosNotificacion = new()
            {
                Correo = correoDestinatario,
                IdAplicacion = idAplicacion,
                NombreUsuario = "InterPayInformeDescuentos",
                IdProcesoCorreo = plantillaCorreo.PRO_IDProceso,
                IdMensajeCorreo = plantillaCorreo.MSN_IdMensajeSolicitud,
                Parametros = parametrosParaCorreo
            };

            await integraciones.NotificacionCorreoIndividual(datosNotificacion);
        }
        private record ObtenerDetalleMovilizadosPorClientesCommand (List<ObtenerCantidadRequestDto> datos);
        public async Task<List<ResponseConsultaMovientosInterpay>> ObtenerInformacionCantidadGuiasCuentaEnvios(List<ObtenerCantidadRequestDto> datos)
        {
           
            string urlServicio = configuration.GetRequiredSection("ServiciosExternos:UrlCuentaEnviosCloud").Value+ "CuentaEnvios/ObtenerMovilizados";

            Respuesta<List<ResponseConsultaMovientosInterpay>>? respuestaApi = null;
            ObtenerDetalleMovilizadosPorClientesCommand command = new(datos);
            string cuerpoPeticion = JsonSerializer.Serialize(command);
            try
            {
                respuestaApi = await integraciones.SolicitarTokenKeycloak(async (token) =>
                {
                    return await integraciones.SendRequestAsync<Respuesta<List<ResponseConsultaMovientosInterpay>>?>(
                        HttpMethod.Post,
                        urlServicio,
                        headers: new Dictionary<string, string>
                         {
                           { "Authorization", $"Bearer {token}" }
                        },
                        content: cuerpoPeticion
                    );
                });
            }
            catch (Exception ex)
            {
                respuestaApi = null;
                return [];
            }
            if (respuestaApi?.Resultado == null || respuestaApi.Resultado.Count == 0)
            {
                return [];
            }

            return respuestaApi.Resultado
                .Select(item => new ResponseConsultaMovientosInterpay
                {
                    cliente = item.cliente,
                    cantidadGuias = item.cantidadGuias
                })
                .ToList();
        }

        public async Task EnriquecerConMovilizadosAsync(List<ResponseInformeDescuentoCliente>? items,DateTime fechaInicio,DateTime fechaFinal,EnumTipoDescuento? descuentos,EnumTipoInformeDescuento? tipoInforme)
        {
                if (items is null or { Count: 0 })
            {
                return;
            }

            List<string> numerosDocumento = items
                .Where(item => !string.IsNullOrWhiteSpace(item.NumeroDocumento))
                .Select(item => item.NumeroDocumento!.Trim())
                .Distinct()
                .ToList();

            if (numerosDocumento.Count == 0)
            {
                return;
            }

            if (descuentos == EnumTipoDescuento.Automático )
            {
                ResponseConsultarUltimaFecha ultimaFecha = await repositorio.ObtenerUltimaFechaHistorialBusqueda(fechaFinal);
                DateTime fechaFinConsulta = ultimaFecha?.UltimaFecha ?? DateTime.Now;

                List<ObtenerCantidadRequestDto> datos = await repositorio.ConsultarFechasDescuentosPersonalizados(fechaFinal, items);
                List<ResponseConsultaMovientosInterpay>? movimientosInterpay = await ObtenerInformacionCantidadGuiasCuentaEnvios(datos);

                if (movimientosInterpay is null or { Count: 0 })
                {
                    return;
                }

                Dictionary<string, int> movilizadosPorCliente = AgruparMovilizadosPorCliente(movimientosInterpay);
                bool asignarFechasInforme = tipoInforme == EnumTipoInformeDescuento.InformeDescuentoCliente;

                foreach (ResponseInformeDescuentoCliente item in items)
                {
                    string? documento = item.NumeroDocumento?.Trim();
                    if (string.IsNullOrEmpty(documento) || !movilizadosPorCliente.TryGetValue(documento, out int nuevaCantidad))
                    {
                        continue;
                    }

                    item.MovilizadosInterPay = nuevaCantidad;

                    if (asignarFechasInforme)
                    {
                        item.FechaInicialDescuento = fechaFinal;
                        item.FechaFinalDescuento = fechaFinConsulta;
                    }
                }
            }
            else if (descuentos == EnumTipoDescuento.Personalizado)
            {
                List<ResponseInformeDescuentoCliente> itemsValidos = items
                    .Where(x => !string.IsNullOrWhiteSpace(x.NumeroDocumento))
                    .ToList();

                List<ObtenerCantidadRequestDto> datos = itemsValidos
                    .Select(item => new ObtenerCantidadRequestDto
                    {
                        idCliente = item.NumeroDocumento!.Trim(),
                        fechaInicio = item.FechaInicialDescuento,
                        fechaFin = item.FechaFinalDescuento,
                        rangoFechasExcluidos = []
                    })
                    .ToList();

                List<ResponseConsultaMovientosInterpay>? movimientosInterpay = await ObtenerInformacionCantidadGuiasCuentaEnvios(datos);

                if (movimientosInterpay is null or { Count: 0 })
                {
                    return;
                }

                foreach ((ResponseInformeDescuentoCliente item, ResponseConsultaMovientosInterpay movimiento) in itemsValidos.Zip(movimientosInterpay))
                {
                    item.MovilizadosInterPay = movimiento.cantidadGuias;
                }
            }
        }

        private static Dictionary<string, int> AgruparMovilizadosPorCliente(List<ResponseConsultaMovientosInterpay> movimientos)
        {
            return movimientos
                .Where(m => !string.IsNullOrWhiteSpace(m.cliente))
                .GroupBy(m => m.cliente!.Trim())
                .ToDictionary(g => g.Key, g => g.Sum(x => x.cantidadGuias));
        }
    }
}
