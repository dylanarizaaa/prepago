using _2.SaldosContratosDatos.ModelosPrepago;
using _3.SaldosNegocio.Interface;
using _4.SaldosDatos.Interface;
using _6.DescuentoTransversal.Enumerables;
using _6.SaldosTransversal.Entidades;
using _6.SaldosTransversal.Enumerables;
using _6.SaldosTransversal.Reportes;
using _6.SaldosTransversal.Utilidades;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text;
using System.Text.Json;

namespace _3.SaldosNegocio
{
    public class Negocio(IRepositorio _repositorio, IUtilidades _utilidades, IConfiguration _configuration, IReportes _reportes) : INegocio
    {
        private static readonly HttpClient _httpClient = new();

        public RespuestaGeneral<decimal> ConsultarSaldo(RequestDatosUsuario Datos)
        {
            RespuestaGeneral<decimal> Respuesta = new()
            {
                Resultado = _repositorio.ConsultarSaldo(Datos.NumeroDocumento, Datos.TipoDocumento.ToString(), (short)Datos.TipoPrepago)
            };
            return Respuesta;
        }

        public async Task<RespuestaGeneral<ResponseConsultarMovimientos>> ConsultarMovimientos(RequestConsultarMovimientos requestMovimientos)
        {
            RespuestaGeneral<ResponseConsultarMovimientos> respuesta = new();

            if (ValidarFechasInvalidas(requestMovimientos))
            {
                respuesta.Error = true;
                respuesta.Mensaje = "La fecha inicial no puede ser mayor a la fecha final";
                return respuesta;
            }

            List<int> listaIdTiposMovimiento = string.IsNullOrWhiteSpace(requestMovimientos.IdTiposMovimiento)
                ? []
                : [.. requestMovimientos.IdTiposMovimiento.Split(',').Select(int.Parse)];


            List<short> listaIdEstadosMovimiento = string.IsNullOrWhiteSpace(requestMovimientos.EstadoMovimiento)
                ? []
                : [.. requestMovimientos.EstadoMovimiento.Split(',').Select(short.Parse)];

            ResultadoPaginado<DetalleMovimientosPorCuentum> resultadoPaginado = await _repositorio.ConsultarMovimientos(requestMovimientos, listaIdTiposMovimiento, listaIdEstadosMovimiento);

            if (resultadoPaginado.TotalElementos == 0)
            {
                respuesta.Resultado = new ResponseConsultarMovimientos();
                respuesta.Mensaje = "No se han generado movimientos en la cuenta";
                return respuesta;
            }

            List<Movimientos> lstMovimientos = MapearMovimientos(resultadoPaginado.ListaResultado);

            ResponseConsultarMovimientos datosRespuesta = new()
            {
                TotalRegistros = resultadoPaginado.TotalElementos,
                TotalPaginas = resultadoPaginado.TotalPaginas,
                ListaMovimientos = lstMovimientos
            };

            if (requestMovimientos.DescargarArchivo)
            {
                RespuestaGeneral<bool> resultadoArchivo = await GenerarArchivoFisico(requestMovimientos, datosRespuesta, lstMovimientos);

                if (resultadoArchivo.Error)
                {
                    respuesta.Error = true;
                    respuesta.Mensaje = resultadoArchivo.Mensaje;
                    return respuesta;
                }

                datosRespuesta.ListaMovimientos = null;
            }

            respuesta.Resultado = datosRespuesta;
            return respuesta;
        }

        private static bool ValidarFechasInvalidas(RequestConsultarMovimientos request)
        {
            return request.FechaInicio != new DateTime() &&
                   request.FechaFinal != new DateTime() &&
                   request.FechaFinal < request.FechaInicio;
        }

        private List<Movimientos> MapearMovimientos(List<DetalleMovimientosPorCuentum> listaOrigen)
        {
            List<Movimientos> lstMovimientos = [];

            foreach (DetalleMovimientosPorCuentum item in listaOrigen)
            {
                lstMovimientos.Add(new Movimientos()
                {
                    IdMovimiento = item.IdMovimiento,
                    IdPrePagoCliente = item.IdPrePagoCliente,
                    TipoDocumento = item.IdTipoDocumentoClientePrepago,
                    NumeroDocumento = item.NumeroDocumentoClientePrepago,
                    Nombre = item.NombreClientePrepago,
                    IUC = item.NumeroUnicoClientePrepago,
                    IdTipoMovimiento = item.IdTipoMovimiento,
                    TipoMovimiento = item.TipoMovimientoNombre,
                    TipoMovimientoDescripcion = item.TipoMovimientoDescripcion,
                    Fecha = item.Fecha,
                    DescripcionCorta = item.DescripcionCorta,
                    Descripcion = item.Descripcion,
                    Valor = item.Valor,
                    Banco = item.BancoTransferencia,
                    TipoCuenta = item.TipoCuentaTransferencia,
                    NumeroCuenta = EnmascararCuentaBancaria(item),
                    DetallePago = ExtraerDetallePago(item.DetallePago),
                    NumeroAprobacion = item.NumeroAprobacion,
                    ClienteTransferencia = item.ClienteTransferencia,
                    DocumentoClienteTransferecia = item.DocumentoClienteTransferencia,
                    MotivoRechazo = item.MotivoRechazo,
                    IdEstadoMovimiento = item.IdEstadoMovimiento,
                    EstadoMOvimiento = item.EstadoMovimiento,
                    IdTransaccion = DeterminarIdTransaccion(item)
                });
            }

            return lstMovimientos;
        }

        private string EnmascararCuentaBancaria(DetalleMovimientosPorCuentum item)
        {
            string cuentaBancaria = _utilidades.DesencriptarCuentaBancaria(item.NumeroCuentaTransferencia ?? string.Empty);

            if (string.IsNullOrEmpty(cuentaBancaria) || item.IdTipoMovimiento == 12 || item.IdTipoMovimiento == 13)
            {
                return cuentaBancaria;
            }

            return cuentaBancaria.Length > 4
                ? new string('*', cuentaBancaria.Length - 4) + cuentaBancaria[^4..]
                : cuentaBancaria;
        }

        private static List<DetallePago> ExtraerDetallePago(string? detallePagoJson)
        {
            if (string.IsNullOrEmpty(detallePagoJson))
            {
                return [];
            }

            try
            {
                return JsonSerializer.Deserialize<List<DetallePago>>(detallePagoJson) ?? [];
            }
            catch (JsonException)
            {
                return [];
            }
        }

        private static string DeterminarIdTransaccion(DetalleMovimientosPorCuentum item)
        {
            return (item.IdTipoMovimiento == 6 || item.IdTipoMovimiento == 7)
                ? (item.Ppg ?? item.IdMovimiento.ToString())
                : item.IdMovimiento.ToString();
        }

        private async Task<RespuestaGeneral<bool>> GenerarArchivoFisico(RequestConsultarMovimientos request, ResponseConsultarMovimientos datosRespuesta, List<Movimientos> lstMovimientos)
        {
            string tipoDocumento = request.TipoDocumento.ToString();
            string numeroDocumento = request.NumeroDocumento!;

            ClientePrp? dataCliente = _repositorio.ConsultarCliente(tipoDocumento, numeroDocumento);
            if (dataCliente == null)
            {
                return new RespuestaGeneral<bool>() { Error = true, Mensaje = "No se encontró información del cliente para generar el archivo" };
            }

            RespuestaGeneral<ResponseClienteDescuento> respuestaDescuentos = await ConsultarDescuentos(tipoDocumento, numeroDocumento);
            if (respuestaDescuentos.Error)
            {
                return new RespuestaGeneral<bool>() { Error = true, Mensaje = respuestaDescuentos.Mensaje };
            }

            decimal saldoDisponible = _repositorio.ConsultarSaldo(numeroDocumento, tipoDocumento, (short)request.TipoPrepago);
            string logoInterUrl = _configuration.GetRequiredSection("ServiciosExternos:CloudFront").Value + "/mf-interpay/img/logo.png";
            byte[] logoBytes = [];

            try
            {
                logoBytes = await _httpClient.GetByteArrayAsync(logoInterUrl);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[GENERARARCHIVOFISICO] Advertencia: No se pudo descargar el logo para el archivo físico desde {logoInterUrl}. Error: {ex.Message}");
            }

            GenerarArchivo(datosRespuesta, lstMovimientos, request, dataCliente, saldoDisponible, respuestaDescuentos.Resultado!, logoBytes);

            return new RespuestaGeneral<bool>() { Error = false, Resultado = true };
        }

        private async Task<RespuestaGeneral<ResponseClienteDescuento>> ConsultarDescuentos(string tipoDocumento, string numeroDocumento)
        {
            string apiUrl = _configuration.GetRequiredSection("ServiciosExternos:UrlApiPrepago").Value + "api/Descuento/ConsultarDescuentos";

            RespuestaGeneral<ResponseClienteDescuento>? respuestaServicio = await _utilidades.SolicitarTokenKeycloak(async (token) =>
            {
                return await _utilidades.SendRequestAsync<RespuestaGeneral<ResponseClienteDescuento>?>(
                    HttpMethod.Get,
                    apiUrl,
                    headers: new Dictionary<string, string>
                    {
                        { "Authorization", $"Bearer {token}" }
                    },
                    parameters: new Dictionary<string, string>
                    {
                        { "numeroIdentificacion", numeroDocumento },
                        { "tipoIdentificacion", tipoDocumento }
                    }
                );
            });

            RespuestaGeneral<ResponseClienteDescuento> respuestaFallida = new() { Error = true };

            if (respuestaServicio == null || respuestaServicio.Error)
            {
                respuestaFallida.Mensaje = "Error al consultar los descuentos del cliente en el servicio externo.";
                return respuestaFallida;
            }

            if (respuestaServicio.Resultado == null)
            {
                respuestaFallida.Mensaje = "El servicio respondió correctamente, pero no devolvió datos de descuento.";
                return respuestaFallida;
            }

            if (respuestaServicio.Resultado.Descuento?.Conceptos != null)
            {
                foreach (ResponseDetalleConcepto concepto in respuestaServicio.Resultado.Descuento.Conceptos)
                {
                    if (string.IsNullOrWhiteSpace(concepto.NombreConcepto)) continue;

                    string nombreLimpio = concepto.NombreConcepto.Trim();

                    if (nombreLimpio.Equals(EnumConceptoDescuento.Flete.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        concepto.NombreConcepto = "fletes";
                    }
                    else if (nombreLimpio.Equals(EnumConceptoDescuento.PagoEnCasa.ToString(), StringComparison.OrdinalIgnoreCase) ||
                             nombreLimpio.Equals("Pago en casa", StringComparison.OrdinalIgnoreCase))
                    {
                        concepto.NombreConcepto = "Pago en Casa";
                    }
                }
            }

            return respuestaServicio;
        }

        private void GenerarArchivo(ResponseConsultarMovimientos datosRespuesta, List<Movimientos> listaMovimientos, RequestConsultarMovimientos request, ClientePrp dataCliente, decimal saldoDisponible, ResponseClienteDescuento datosDescuento, byte[] logoBytes)
        {
            if (request.TipoArchivo == EnumTipoArchivo.Excel)
            {
                datosRespuesta.ArchivoBytes = _reportes.GenerarExcelMovimientos(listaMovimientos, request, dataCliente, saldoDisponible, datosDescuento);
                datosRespuesta.NombreArchivo = "Reporte de Mis Movimientos.xlsx";
                datosRespuesta.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            else if (request.TipoArchivo == EnumTipoArchivo.PDF)
            {
                datosRespuesta.ArchivoBytes = _reportes.GenerarPdfMovimientos(listaMovimientos, request, dataCliente, saldoDisponible, datosDescuento, logoBytes);
                datosRespuesta.NombreArchivo = "Reporte de Mis Movimientos.pdf";
                datosRespuesta.ContentType = "application/pdf";
            }
        }

        public RespuestaGeneral<ResponseCuentaPrepago> ConsultarCuentaPrepago(RequestDatosUsuario Datos)
        {
            RespuestaGeneral<ResponseCuentaPrepago> Respuesta = new();

            PrepagoClientePrp? Resultado = _repositorio.ConsultarCuentaPrepago(Datos.NumeroDocumento ?? string.Empty, Datos.TipoDocumento.ToString(), (short)Datos.TipoPrepago, (short)EnumEstadoPrepago.Activo);
            if (Resultado != null && Resultado.PpcIdPrepagoCliente != 0)
            {
                string? celular = Resultado.PpcIdClienteNavigation?.CppNumeroCelular;
                string correo = CorreoFormato(Resultado.PpcIdClienteNavigation?.CppCorreoElectronico);

                celular = string.IsNullOrWhiteSpace(celular) ? "" : $"{celular[..3]}****{celular.Substring(celular.Length - 2, 2)}";
                Respuesta.Resultado = new()
                {
                    IdCuentaPrepago = Resultado.PpcIdPrepagoCliente,
                    TieneCuentaPrepago = true,
                    Celular = celular,
                    Correo = correo,
                    TieneCuentaCelular = !string.IsNullOrEmpty(Resultado.PpcIdClienteNavigation?.CppNumeroCelular),
                    TieneCuentaCorreo = !string.IsNullOrEmpty(Resultado.PpcIdClienteNavigation?.CppCorreoElectronico)
                };
            }
            else
            {
                Respuesta.Resultado = new()
                {
                    TieneCuentaPrepago = false,
                };
            }

            return Respuesta;
        }

        public async Task<RespuestaGeneral<ResponseNumeroBolsillo>> ConsultarBolsilloUsuario(RequestDatosUsuario request)
        {
            ResponseNumeroBolsillo? resultado = await _repositorio.ConsultarNumeroBolsillo(
                request.TipoDocumento.ToString(),
                request.NumeroDocumento!,
                (short)request.TipoPrepago
            );

            if (resultado == null)
            {
                return new()
                {
                    Resultado = resultado,
                    Descripcion = "Fallido",
                    Error = true,
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Mensaje = "No se encontró un bolsillo para los datos suministrados"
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
                    Mensaje = "Se consulto el bolsillo correctamente"
                };
            }
        }

        private static string CorreoFormato(string? valor)
        {
            string resultado = string.Empty;
            if (!string.IsNullOrWhiteSpace(valor))
            {
                int atIndex = valor.IndexOf('@');
                string asteriscos = string.Empty;
                string obfuscatedPrefixFin = string.Empty;
                if (atIndex > 0)
                {
                    string prefix = valor[..atIndex];
                    int obfuscatedLength = 1;
                    if (prefix.Length == 1)
                    {
                        obfuscatedLength = 1;
                    }
                    else if (prefix.Length < 4)
                    {
                        obfuscatedLength = Math.Abs(prefix.Length / 2);
                        asteriscos = prefix.Length <= 2 ? "" : "*";
                        obfuscatedPrefixFin = prefix.Substring(atIndex - 1, 1);
                    }
                    else
                    {
                        obfuscatedPrefixFin = prefix.Substring(atIndex - 1, 1);
                        if ((atIndex - 2) < 4)
                        {
                            StringBuilder bld = new();
                            for (int i = 0; i < atIndex - 2; ++i)
                            {
                                bld.Append('*');
                            }
                            asteriscos = bld.ToString();
                        }
                        else
                        {
                            asteriscos = "****";
                        }
                    }
                    string obfuscatedPrefix = $"{prefix[..obfuscatedLength]}{asteriscos}";
                    string domain = valor[atIndex..];
                    domain = domain[..Math.Min(2, domain.Length)];
                    resultado = $"{obfuscatedPrefix}{obfuscatedPrefixFin}{domain}****";
                }
            }
            return resultado;
        }

        /// <summary>
        /// Método que consulta el listado de precios a recargar
        /// </summary>
        /// <returns></returns>
        public RespuestaGeneral<List<decimal>> ConsultaPreciosRecargaQr()
        {
            RespuestaGeneral<List<decimal>> Respuesta = new()
            {
                Resultado = _repositorio.ConsultaPreciosRecargaQr()
            };
            return Respuesta;
        }


        /// <summary>
        /// Consulta los valores de transferencia asociados a una lista de solicitudes.
        /// </summary>
        /// <param name="ListaSolicitudes">Lista de identificadores de solicitudes de transferencia.</param>
        /// <returns>
        /// Un objeto <see cref="RespuestaGeneral{List{ResponseValorTransferencia}}"/> que contiene la lista de valores de transferencia encontrados.
        /// Si no se encuentran datos, la respuesta tendrá la propiedad <c>Error</c> en <c>true</c> y un mensaje descriptivo.
        /// </returns>
        public RespuestaGeneral<List<ResponseValorTransferencia>> ConsultarPreciosSolcitudTransferencia(List<string?> ListaSolicitudes)
        {
            RespuestaGeneral<List<ResponseValorTransferencia>> Respuesta = new();

            List<ResponseValorTransferencia> ResultadoListaRespuesta = _repositorio.ConsultarPreciosSolcitudTransferencia(ListaSolicitudes);
            if (ResultadoListaRespuesta == null || ResultadoListaRespuesta.Count == 0)
            {
                Respuesta.Error = true;
                Respuesta.Mensaje = "NO sé encontraron datos de las solicitudes de tranferencia.";
                return Respuesta;
            }
            Respuesta.Resultado = ResultadoListaRespuesta;
            return Respuesta;
        }
    }
}
