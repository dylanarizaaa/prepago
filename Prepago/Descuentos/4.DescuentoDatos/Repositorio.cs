using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using MySql.Data.MySqlClient;
using System.Transactions;

using _2.DescuentoContratoDatos.ModelosPrepago;
using _2.DescuentoContratoDatos.ModelosPrepago.Context;
using _4.DescuentoDatos.Interface;
using _6.DescuentoTransversal.Entidades;
using _6.DescuentoTransversal.Entidades.ProcesamientoAutomatico;
using _6.DescuentoTransversal.Entidades.ProyeccionDescuento;
using _6.DescuentoTransversal.Enumerables;
using _6.DescuentoTransversal.Generico;
using _6.DescuentoTransversal.Interface;

namespace _4.DescuentoDatos
{
    public class Repositorio(PrepagoContext _db, IUtilidades _utilidades) : IRepositorio
    {
        #region DescuentoPersonalizado
        public async Task<bool> AgregarDescuento(DescuentoInterPayPrp descuento, List<DescuentoConceptoInterpayPrp> concepto, string usuario)
        {
            using IDbContextTransaction transaccion = await _db.Database.BeginTransactionAsync();
            try
            {
                List<DescuentoInterPayPrp> descuentoExistente = ConsultarDescuentoExistentePorCliente(descuento.DipIdPrepagoCliente);

                if (descuentoExistente.Count != 0)
                {

                    List<int> idsDescuentos = [.. descuentoExistente.Select(d => d.DipIdDescuento)];
                    List<DescuentoConceptoInterpayPrp> descuentosConceptoExistentes = [.. idsDescuentos.SelectMany(idDescuento => ConsultarDescuentoConceptoExistentePorIdDescuento(idDescuento))];

                    if (descuentosConceptoExistentes.Count != 0)
                    {
                        await MoverDescuentoConceptoAuditoria(descuentosConceptoExistentes, usuario);
                    }
                    await MoverDescuentoAuditoria(descuentoExistente, usuario);
                }

                EntityEntry<DescuentoInterPayPrp> resultado = _db.DescuentoInterPayPrps.Add(descuento);
                await _db.SaveChangesAsync();

                List<DescuentoConceptoInterpayPrp> conceptosConIdDescuento = [.. concepto
                    .Select(conceptoItem =>
                    {
                        conceptoItem.DciIdDescuento = resultado.Entity.DipIdDescuento;
                        return conceptoItem;
                    })];

                _db.DescuentoConceptoInterpayPrps.AddRange(conceptosConIdDescuento);
                await _db.SaveChangesAsync();

                await transaccion.CommitAsync();
                return true;
            }
            catch
            {
                await transaccion.RollbackAsync();
                return false;
            }
        }
        public async Task<bool> EliminarDescuento(List<DescuentoInterPayPrp> descuentosExistentes, string usuario)
        {
            using IDbContextTransaction transaccion = await _db.Database.BeginTransactionAsync();
            try
            {
                List<int> idsDescuentos = [.. descuentosExistentes.Select(x => x.DipIdDescuento)];

                // Obtiene todos los conceptos de descuento relacionados con estos descuentos
                List<DescuentoConceptoInterpayPrp> descuentosConceptoExistentes = [.. idsDescuentos.SelectMany(idDescuento => ConsultarDescuentoConceptoExistentePorIdDescuento(idDescuento))];

                if (descuentosConceptoExistentes.Count > 0)
                {
                    await MoverDescuentoConceptoAuditoria(descuentosConceptoExistentes, usuario);
                }
                await MoverDescuentoAuditoria(descuentosExistentes, usuario);


                await transaccion.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaccion.RollbackAsync();
                return false;
            }
        }

        /// <summary>
        /// Metodo para obtener el ultimo descuento por identificacion y tipo de identificacion
        /// </summary>
        /// <param name="numeroDocumento">Numero identificacion cliente</param>
        /// <param name="tipoDocumento">Tipo identificacion cliente</param>
        /// <param name="tipoPrepago">Tipo de prepago por defecto PortalClientes</param>
        /// <returns></returns>
        public async Task<DescuentoInterPayPrp?> ConsultarUltimoDescuentoxIdentificacion(string numeroDocumento, EnumTipoDocumento tipoDocumento, EnumTipoPrepago tipoPrepago)
        {
            return await _db.DescuentoInterPayPrps
                .AsNoTracking()
                // CAMINO A: Si es Automático
                .Include(x => x.DipIdRangoNavigation)
                    .ThenInclude(r => r!.RangoConceptoDescuentoPrps)
                        .ThenInclude(rc => rc.RcdIdConceptoNavigation)
                .Include(x => x.DipIdRangoNavigation)
                    .ThenInclude(r => r!.RedIdPeriodoNavigation)

                // CAMINO B: Si es Personalizado
                .Include(x => x.DescuentoConceptoInterpayPrps)
                    .ThenInclude(dc => dc.DciIdConceptoNavigation)

                .Where(x => x.DipIdPrepagoClienteNavigation.PpcIdClienteNavigation.CppNumeroDocumento == numeroDocumento &&
                            x.DipIdPrepagoClienteNavigation.PpcIdClienteNavigation.CppIdTipoDocumento == tipoDocumento.ToString() &&
                            x.DipIdPrepagoClienteNavigation.PpcIdTipoPrepago == (short)tipoPrepago)
                .OrderByDescending(x => x.DipFecha)
                .FirstOrDefaultAsync();
        }

        private async Task<List<ResponseDescuento>> ListarDescuentosxIdCliente(long idCliente, RequestPaginarDescuentos request)
        {
            request.NumeroPagina = request.NumeroPagina > 0 ? request.NumeroPagina : 1;
            request.TamanoPagina = request.TamanoPagina > 0 ? request.TamanoPagina : 10;

            List<DescuentoInterPayPrp> descuentosActivos = ConsultarDescuentoExistentePorCliente(idCliente);

            List<AuditoriaDescuentoInterPayPrp> descuentosInactivos = await ConsultarDescuentoAuditoriaExistentePorCliente(idCliente);

            List<ResponseDescuento> listaDescuento = [];

            descuentosActivos.ForEach(descuentoActivo => listaDescuento.Add(new ResponseDescuento
            {
                FechaCambio = descuentoActivo.DipFecha,
                Acta = descuentoActivo.DipActa ?? string.Empty,
                TipoDescuento = (EnumTipoDescuento)(descuentoActivo.DipIdTipoDescuento ?? 0),
                NombreUsuarioGraba = descuentoActivo.DipUsuarioCreacion,
                IdDescuento = descuentoActivo.DipIdDescuento,
                FechaVigencia = descuentoActivo.DipFechaVigencia,
                Estado = true
            }));

            descuentosInactivos.ForEach(descuentoActivo => listaDescuento.Add(new ResponseDescuento
            {
                FechaCambio = descuentoActivo.AdipFecha,
                Acta = descuentoActivo.AdipActa ?? string.Empty,
                TipoDescuento = (EnumTipoDescuento)(descuentoActivo.AdipIdTipoDescuento ?? 0),
                NombreUsuarioGraba = descuentoActivo.AdipUsuarioCreacion,
                IdDescuento = descuentoActivo.AdipIdDescuento,
                FechaVigencia = descuentoActivo.AdipFechaVigencia,
                Estado = false
            }));

            List<ResponseDescuento> listaDescuentos = [.. listaDescuento.OrderByDescending(o => o.FechaCambio)
                .Skip((request.NumeroPagina  - 1) * request.TamanoPagina)
                .Take(request.TamanoPagina)];

            return listaDescuentos;
        }

        public int CantidadDescuentosxIdCliente(long idCliente)
        {
            int countDescuentosActivos = _db.DescuentoInterPayPrps.Where(x => x.DipIdPrepagoCliente == idCliente).Count();
            int countAuditoria = _db.AuditoriaDescuentoInterPayPrps.Where(x => x.AdipIdPrepagoCliente == idCliente).Count();
            return countDescuentosActivos + countAuditoria;
        }
        public async Task<PrepagoClientePrp?> ConsultarCuentaPrepago(string numeroDocumento, EnumTipoDocumento idTipoDocumento, short tipoPrepago, short estadoPrepago)
        {
            PrepagoClientePrp? resultado = await _db.PrepagoClientePrps
                            .Include(x => x.PpcIdClienteNavigation)
                            .Where(x => x.PpcIdTipoPrepago == tipoPrepago
                            && x.PpcIdClienteNavigation.CppIdTipoDocumento == idTipoDocumento.ToString()
                            && x.PpcIdClienteNavigation.CppNumeroDocumento == numeroDocumento
                            && x.PpcIdEstadoPrepago == estadoPrepago)
                            .FirstOrDefaultAsync();

            return resultado;
        }
        public async Task<PrepagoClientePrp?> ConsultarCuentaPrepagoXIdClientePrepago(long idCliente)
        {
            PrepagoClientePrp? resultado = await _db.PrepagoClientePrps
                            .Include(x => x.PpcIdClienteNavigation)
                            .Where(x => x.PpcIdPrepagoCliente == idCliente)
                            .FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<ResponseDescuentoDetalle?> ConsultarDetalleDescuento(long idCliente, int idDescuento)
        {
            List<ConceptoDescuento> conceptos = [];

            DescuentoInterPayPrp? descuentoActivo = await _db.DescuentoInterPayPrps
                .AsNoTracking()
                .Include(d => d.DipIdRangoNavigation)
                    .ThenInclude(r => r!.RangoConceptoDescuentoPrps)
                        .ThenInclude(rc => rc.RcdIdConceptoNavigation)
                .Include(d => d.DescuentoConceptoInterpayPrps)
                    .ThenInclude(dc => dc.DciIdConceptoNavigation)
                .FirstOrDefaultAsync(d => d.DipIdDescuento == idDescuento && d.DipIdPrepagoCliente == idCliente);

            if (descuentoActivo != null)
            {
                if (descuentoActivo.DipIdRango.HasValue)
                {
                    List<ConceptoDescuento> conceptosAutomatico = await ConsultarConceptosDescuentoAutomatico(descuentoActivo);
                    conceptos.AddRange(conceptosAutomatico);
                }
                else
                {
                    List<ConceptoDescuento> conceptosPersonalizado = await ConsultarConceptosDescuentoPersonalizado(descuentoActivo);
                    conceptos.AddRange(conceptosPersonalizado);
                }
            }

            AuditoriaDescuentoInterPayPrp? descuentoAuditoria = await _db.AuditoriaDescuentoInterPayPrps
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AdipIdDescuento == idDescuento && a.AdipIdPrepagoCliente == idCliente);

            if (descuentoAuditoria != null)
            {
                EnumTipoDescuento tipoDescuento = (EnumTipoDescuento)descuentoAuditoria.AdipIdTipoDescuento!;
                List<ConceptoDescuento> conceptosAuditoria = await ConsultarConceptosDescuentoAuditoria(idDescuento, tipoDescuento);
                conceptos.AddRange(conceptosAuditoria);
            }

            if (conceptos.Count == 0)
            {
                return null;
            }

            List<ConceptoDescuento> detalleConceptos = [.. conceptos
                .GroupBy(x => x.IdConcepto)
                .Select(g => g.First())
                .OrderBy(c => c.IdConcepto)];

            return new ResponseDescuentoDetalle
            {
                DetalleDescuento = detalleConceptos
            };
        }

        private async Task<List<ConceptoDescuento>> ConsultarConceptosDescuentoAutomatico(DescuentoInterPayPrp descuento)
        {
            if (!descuento.DipIdRango.HasValue || descuento.DipIdRangoNavigation == null)
            {
                return [];
            }

            int idRango = descuento.DipIdRango.Value;

            return await _db.RangoEnviosDescuentoPrps
                .AsNoTracking()
                .Where(r => r.RedIdRango == idRango)
                .SelectMany(r => r.RangoConceptoDescuentoPrps)
                .Select(rc => new ConceptoDescuento
                {
                    IdConcepto = rc.RcdIdConcepto,
                    NombreConcepto = rc.RcdIdConceptoNavigation != null ? rc.RcdIdConceptoNavigation.CdeNombreConcepto : string.Empty,
                    PorcentajeDescuentoConcepto = rc.RcdPorcentajeDescuento
                })
                .ToListAsync();
        }

        private async Task<List<ConceptoDescuento>> ConsultarConceptosDescuentoPersonalizado(DescuentoInterPayPrp descuento)
        {
            return await _db.DescuentoConceptoInterpayPrps
                .AsNoTracking()
                .Where(dc => dc.DciIdDescuento == descuento.DipIdDescuento)
                .Join(_db.ConceptoDescuentoPrps,
                    dc => dc.DciIdConcepto,
                    cd => cd.CdeIdConcepto,
                    (dc, cd) => new ConceptoDescuento
                    {
                        IdConcepto = dc.DciIdConcepto,
                        NombreConcepto = cd.CdeNombreConcepto,
                        PorcentajeDescuentoConcepto = dc.DciPorcentajeDescuento
                    })
                .ToListAsync();
        }

        private async Task<List<ConceptoDescuento>> ConsultarConceptosDescuentoAuditoria(int idDescuento, EnumTipoDescuento tipoDescuento)
        {

            if (tipoDescuento == EnumTipoDescuento.Automático)
            {
                return await _db.RangoConceptoDescuentoPrps
                .AsNoTracking()
                .Join(_db.AuditoriaDescuentoInterPayPrps,
                    ad => ad.RcdIdRango,
                    adc => adc.AdipIdRango,
                    (ad, adc) => new { ad, adc })
                .Where(r => r.ad.RcdIdRango == r.adc.AdipIdRango && r.adc.AdipIdDescuento == idDescuento)
                .Select(rc => new ConceptoDescuento
                {
                    IdConcepto = rc.adc.AdipIdDescuento,
                    NombreConcepto = rc.ad.RcdIdConceptoNavigation.CdeNombreConcepto,
                    PorcentajeDescuentoConcepto = rc.ad.RcdPorcentajeDescuento
                })
                .ToListAsync();
            }

            return await _db.AuditoriaDescuentoConceptoInterPayPrps
                .AsNoTracking()
                .Where(x => x.AdciIdDescuento == idDescuento)
                .Join(_db.ConceptoDescuentoPrps,
                    ad => ad.AdciIdConcepto,
                    adc => adc.CdeIdConcepto,
                    (ad, adc) => new { ad, adc })
                .Select(x => new ConceptoDescuento
                {
                    IdConcepto = x.adc.CdeIdConcepto,
                    NombreConcepto = x.adc.CdeNombreConcepto,
                    PorcentajeDescuentoConcepto = x.ad.AdciPorcentajeDescuento
                }).ToListAsync();
        }

        #endregion

        #region General
        public List<ParametrosPrepagoPrp> ConsultarParametros(List<string> Parametros)
        {
            return [.. _db.ParametrosPrepagoPrps
                      .AsNoTracking()
                      .Where(x => Parametros.Contains(x.PprIdParametro))];
        }

        public List<ConceptoDescuentoPrp> ConsultarConceptos()
        {
            return [.. _db.ConceptoDescuentoPrps.AsNoTracking()];
        }
        public List<DescuentoInterPayPrp> ConsultarDescuentoExistentePorCliente(long IdCliente)
        {
            return [.. _db.DescuentoInterPayPrps.Where(x => x.DipIdPrepagoCliente == IdCliente)];
        }
        private Task<List<AuditoriaDescuentoInterPayPrp>> ConsultarDescuentoAuditoriaExistentePorCliente(long idCliente)
        {
            return _db.AuditoriaDescuentoInterPayPrps.Where(x => x.AdipIdPrepagoCliente == idCliente).ToListAsync();
        }
        #endregion

        #region Auditoria
        public async Task MoverDescuentoAuditoria(List<DescuentoInterPayPrp> descuentosExistentes, string usuario)
        {
            try
            {
                List<AuditoriaDescuentoInterPayPrp> ListaAuditoriaDescuentos = [.. descuentosExistentes
                .Select(descuento => new AuditoriaDescuentoInterPayPrp
                {
                    AdipIdDescuento = descuento.DipIdDescuento,
                    AdipIdPrepagoCliente = descuento.DipIdPrepagoCliente,
                    AdipIdRango = descuento.DipIdRango,
                    AdipCantidadGuia = descuento.DipCantidadGuia,
                    AdipFecha = descuento.DipFecha,
                    AdipUsuarioCreacion = descuento.DipUsuarioCreacion,
                    AdipActa = descuento.DipActa,
                    AdipIdTipoDescuento = descuento.DipIdTipoDescuento,
                    AdipFechaVigencia = descuento.DipFechaVigencia,
                    AdipModificadoPor = usuario,
                    AdipFechaModificacion = _utilidades.ObtenerFechaColombia()
                })];

                _db.AuditoriaDescuentoInterPayPrps.AddRange(ListaAuditoriaDescuentos);
                _db.DescuentoInterPayPrps.RemoveRange(descuentosExistentes);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al mover los descuentos a auditoría: " + ex.Message, ex);
            }
        }
        public async Task MoverDescuentoConceptoAuditoria(List<DescuentoConceptoInterpayPrp> descuentosConceptoExistentes, string usuario)
        {
            try
            {
                List<AuditoriaDescuentoConceptoInterPayPrp> listaAuditoriaDescuentosConcepto = [.. descuentosConceptoExistentes
                    .Select(descuentoConceptoExistente => new AuditoriaDescuentoConceptoInterPayPrp
                    {
                        AdciIdDescuentoConcepto = descuentoConceptoExistente.DciIdDescuentoConcepto,
                        AdciIdDescuento = descuentoConceptoExistente.DciIdDescuento,
                        AdciIdConcepto = descuentoConceptoExistente.DciIdConcepto,
                        AdciPorcentajeDescuento = descuentoConceptoExistente.DciPorcentajeDescuento,
                        AdciFechaVigencia = descuentoConceptoExistente.DciFechaVigencia ?? _utilidades.ObtenerFechaColombia(),
                        AdciFechaCreacion = descuentoConceptoExistente.DciFechaCreacion,
                        AdciUsuarioCreacion = descuentoConceptoExistente.DciUsuarioCreacion ?? string.Empty,
                        AdciModificadoPor = usuario,
                        AdciFechaModificacion = _utilidades.ObtenerFechaColombia()
                    })];

                _db.AuditoriaDescuentoConceptoInterPayPrps.AddRange(listaAuditoriaDescuentosConcepto);
                _db.DescuentoConceptoInterpayPrps.RemoveRange(descuentosConceptoExistentes);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al mover los descuentos concepto a auditoría: " + ex.Message, ex);
            }
        }
        public List<DescuentoConceptoInterpayPrp> ConsultarDescuentoConceptoExistentePorIdDescuento(int idDescuento) =>
           [.. _db.DescuentoConceptoInterpayPrps.Where(x => x.DciIdDescuento == idDescuento)];

        #endregion

        #region DescuentoAutomatico

        public async Task<List<RangoDetalle>> ConsultarReglaDetallePorIdPeriodoAsync(int idPeriodo)
        {
            List<RangoDetalle> resultado = [.. _db.RangoEnviosDescuentoPrps
                .AsNoTracking()
                .Where(rango => rango.RedIdPeriodo == idPeriodo)
                .Include(rango => rango.RangoConceptoDescuentoPrps)
                    .ThenInclude(concepto => concepto.RcdIdConceptoNavigation)
                .Select(rango => new RangoDetalle
                {
                    IdRango = rango.RedIdRango,
                    RangoDesde = rango.RedRangoDesde,
                    RangoHasta = rango.RedRangoHasta,
                    RangoDesdePromedio = rango.RedRangoDesdePromedio,
                    RangoHastaPromedio = rango.RedRangoHastaPromedio,

                    Conceptos = rango.RangoConceptoDescuentoPrps.Select(concepto => new RangoConceptoDetalle
                    {
                        IdConcepto = concepto.RcdIdConcepto,
                        PorcentajeDescuento = concepto.RcdPorcentajeDescuento,
                        NombreConcepto = concepto.RcdIdConceptoNavigation.CdeNombreConcepto,
                        CodigoConcepto = concepto.RcdIdConceptoNavigation.CdeCodigoConcepto
                    }).ToList()
                })];

            return resultado;
        }

        public async Task InsertarReglasConHistorial(PeriodoEnviosDescuentoPrp periodo, List<HistorialEjecucionDescuentoAutomaticoPrp> historial)
        {
            using TransactionScope transaccion = new(TransactionScopeAsyncFlowOption.Enabled);
            _db.PeriodoEnviosDescuentoPrps.Add(periodo);
            await _db.SaveChangesAsync();

            foreach (HistorialEjecucionDescuentoAutomaticoPrp item in historial)
            {
                item.HedIdPeriodo = periodo.PedIdPeriodo;
            }

            _db.HistorialEjecucionDescuentoAutomaticoPrps.AddRange(historial);
            await _db.SaveChangesAsync();

            transaccion.Complete();
        }

        public async Task CancelarReglasExistentes(List<int> idsPeriodos)
        {
            await _db.PeriodoEnviosDescuentoPrps
                .Where(p => idsPeriodos.Contains(p.PedIdPeriodo))
                .ExecuteUpdateAsync(s => s.SetProperty(
                    p => p.PedIdEstado,
                    (int)EnumEstadoRangoDescuento.Cancelado));

            await _db.HistorialEjecucionDescuentoAutomaticoPrps
            .Where(h => idsPeriodos.Contains(h.HedIdPeriodo) &&
                h.HedIdEstadoHistorialEjecucion == (short)EnumEstadoHistorialEjecucion.Pendiente)
            .ExecuteUpdateAsync(s => s.SetProperty(
                h => h.HedIdEstadoHistorialEjecucion,
                (short)EnumEstadoHistorialEjecucion.Cancelado));
        }

        public async Task<ResultadoPaginado<ResponseReglasHistorico>> ConsultarHistoricoReglas(RequestPaginarDatosHistorico request)
        {
            request.NumeroPagina = request.NumeroPagina > 0 ? request.NumeroPagina : 1;
            request.TamanoPagina = request.TamanoPagina > 0 ? request.TamanoPagina : 10;

            IQueryable<PeriodoEnviosDescuentoPrp> query = _db.PeriodoEnviosDescuentoPrps
                .Include(p => p.PedIdEstadoNavigation)
                .Include(p => p.PedIdFormaNavigation)
                .Include(p => p.RangoEnviosDescuentoPrps)
                .ThenInclude(r => r.RangoConceptoDescuentoPrps)
                .ThenInclude(rc => rc.RcdIdConceptoNavigation)
                .AsNoTracking();

            if (request.Estado.HasValue)
            {
                int estadoInt = (int)request.Estado.Value;
                query = query.Where(r => r.PedIdEstado == estadoInt);
            }

            if (request.Desde.HasValue)
            {
                query = query.Where(r => r.PedFechaCreacion >= request.Desde.Value.Date);
            }

            if (request.Hasta.HasValue)
            {
                query = query.Where(r => r.PedFechaCreacion < request.Hasta.Value.Date.AddDays(1));
            }

            query = query.OrderByDescending(r => r.PedFechaCreacion);
            int cantidadRegistros = await query.CountAsync();

            List<ResponseReglasHistorico> listaDatos = await query
               .Skip((request.NumeroPagina - 1) * request.TamanoPagina)
               .Take(request.TamanoPagina)
               .Select(r => new ResponseReglasHistorico
               {
                   Numero = 0,
                   Tipo = r.PedIdFormaNavigation.TadNombre,
                   Desde = r.PedFechaInicio,
                   Hasta = r.PedFechaFin,
                   UsuarioCreador = r.PedUsuarioCreacion,
                   FechaCreacion = r.PedFechaCreacion,
                   Estado = r.PedIdEstadoNavigation.ErdNombre,
                   Periodo = r.PedIdPeriodo,
                   FechaGestion = r.PedFechaModificacion
               })
               .ToListAsync();

            ResultadoPaginado<ResponseReglasHistorico> listaPaginada = ResultadoPaginado<ResponseReglasHistorico>.CrearPaginado(
                listaDatos,
                request.NumeroPagina,
                request.TamanoPagina,
                cantidadRegistros);

            return listaPaginada;
        }

        public async Task<ResultadoPaginado<ResponseReglasDescuento>> ConsultarReglasDescuento(RequestPaginarDatos request)
        {
            request.NumeroPagina = request.NumeroPagina > 0 ? request.NumeroPagina : 1;
            request.TamanoPagina = request.TamanoPagina > 0 ? request.TamanoPagina : 10;

            IQueryable<PeriodoEnviosDescuentoPrp> query = _db.PeriodoEnviosDescuentoPrps
                .Include(p => p.PedIdEstadoNavigation)
                .Include(p => p.PedIdFormaNavigation)
                .Include(p => p.RangoEnviosDescuentoPrps)
                .ThenInclude(r => r.RangoConceptoDescuentoPrps)
                .ThenInclude(rc => rc.RcdIdConceptoNavigation)
                .AsNoTracking();

            query = query.Where(r => r.PedIdEstado == (int)EnumEstadoRangoDescuento.Pendiente);
            query = query.OrderBy(r => r.PedFechaCreacion);
            int cantidadRegistros = await query.CountAsync();

            List<ResponseReglasDescuento> listaDatos = await query
                .Skip((request.NumeroPagina - 1) * request.TamanoPagina)
                .Take(request.TamanoPagina)
                .Select(r => new ResponseReglasDescuento
                {
                    Numero = 0,
                    Tipo = r.PedIdFormaNavigation.TadNombre,
                    Desde = r.PedFechaInicio,
                    Hasta = r.PedFechaFin,
                    UsuarioCreador = r.PedUsuarioCreacion,
                    FechaCreacion = r.PedFechaCreacion,
                    Estado = r.PedIdEstadoNavigation.ErdNombre,
                    Periodo = r.PedIdPeriodo
                })
                .ToListAsync();

            ResultadoPaginado<ResponseReglasDescuento> listaPaginada = ResultadoPaginado<ResponseReglasDescuento>.CrearPaginado(
                listaDatos,
                request.NumeroPagina,
                request.TamanoPagina,
                cantidadRegistros);

            return listaPaginada;
        }

        public async Task ActualizarHistorialPorReglaRechazada(int idPeriodo)
        {
            List<HistorialEjecucionDescuentoAutomaticoPrp> historial = await _db.HistorialEjecucionDescuentoAutomaticoPrps
                 .Where(h =>
                     h.HedIdPeriodo == idPeriodo &&
                     h.HedIdEstadoHistorialEjecucion == (short)EnumEstadoHistorialEjecucion.Pendiente
                     ).ToListAsync();

            if (historial.Count != 0)
            {
                foreach (HistorialEjecucionDescuentoAutomaticoPrp item in historial)
                {
                    item.HedIdEstadoHistorialEjecucion = (short)EnumEstadoHistorialEjecucion.Cancelado;
                }

                await _db.SaveChangesAsync();
            }
        }

        public async Task<PeriodoEnviosDescuentoPrp?> ObtenerPeriodoPorId(int idPeriodo)
        {
            return await _db.PeriodoEnviosDescuentoPrps
                .FirstOrDefaultAsync(p => p.PedIdPeriodo == idPeriodo);
        }

        public async Task ModificarEstadoRegla(PeriodoEnviosDescuentoPrp? periodoEnviosDescuento)
        {
            await _db.SaveChangesAsync();
        }

        public async Task ModificarRangosDescuentos(List<RangoEnviosDescuentoPrp> RangosDescuento)
        {
            await _db.SaveChangesAsync();
        }

        public List<RangoEnviosDescuentoPrp> ConsultarReglasSolapadas(RequestRangoEnvioDescuento request, List<int> estadosABuscar)
        {
            IQueryable<RangoEnviosDescuentoPrp> query = _db.RangoEnviosDescuentoPrps
                .Include(r => r.RedIdPeriodoNavigation)
                .AsNoTracking();

            query = query.Where(r =>
                r.RedIdPeriodoNavigation.PedFechaFin >= request.FechaVigenciaDesde &&
                r.RedIdPeriodoNavigation.PedFechaInicio <= request.FechaVigenciaHasta &&
                estadosABuscar.Contains(r.RedIdPeriodoNavigation.PedIdEstado)
            );

            query = query.OrderBy(r => r.RedIdPeriodoNavigation.PedFechaCreacion);

            return [.. query];
        }
        public async Task<RangoEnviosDescuentoPrp?> ObtenerReglaPorId(int reglaId)
        {
            return await _db.RangoEnviosDescuentoPrps
                .FirstOrDefaultAsync(r => r.RedIdRango == reglaId);
        }

        public List<RangoEnviosDescuentoPrp> ConsultarRangosDescuentos(RequestRangoEnvioDescuento request)
        {
            IQueryable<PeriodoEnviosDescuentoPrp> query = _db.PeriodoEnviosDescuentoPrps
                .Include(p => p.RangoEnviosDescuentoPrps)
                .Include(p => p.PedIdEstadoNavigation)
                .AsNoTracking();

            query = query.Where(p =>
                p.PedFechaFin >= request.FechaVigenciaDesde &&
                p.PedFechaInicio <= request.FechaVigenciaHasta &&
                p.PedIdEstado != (int)EnumEstadoRangoDescuento.Rechazado
            );

            IQueryable<RangoEnviosDescuentoPrp> resultado = query
                .OrderBy(p => p.PedFechaCreacion)
                .SelectMany(p => p.RangoEnviosDescuentoPrps);

            return [.. resultado];
        }

        public async Task<List<PrepagoClientePrp>> ConsultarUsuariosInterpayPaginado(int posicionInicial, int tomar, DateTime fechaReferencia)
        {
            return await _db.PrepagoClientePrps
                .Include(x => x.PpcIdClienteNavigation)
                .Include(x => x.DescuentoInterPayPrps)
                .Where(u => !u.DescuentoInterPayPrps.Any(d =>
                    d.DipFechaVigencia != null &&
                    d.DipFechaVigencia.Value.Date > fechaReferencia.Date))
                .Where(u => !string.IsNullOrEmpty(u.PpcIdClienteNavigation.CppNumeroDocumento))
                .AsNoTracking()
                .OrderBy(x => x.PpcIdPrepagoCliente)
                .Skip(posicionInicial)
                .Take(tomar)
                .ToListAsync();
        }

        public async Task<PeriodoDescuento?> ConsultarPeriodoActualDescuento()
        {
            DateTime fechaActual = _utilidades.ObtenerFechaColombia();

            PeriodoDescuento? periodoActual = await _db.HistorialEjecucionDescuentoAutomaticoPrps
                .AsNoTracking()
                .Include(h => h.HedIdPeriodoNavigation)

                .Where(h => h.HedIdPeriodoNavigation.PedIdEstado == 2 &&
                            fechaActual >= h.HedFechaInicioPeriodo &&
                            fechaActual <= h.HedFechaFinPeriodo)

                .Select(h => new PeriodoDescuento
                {
                    IdPeriodo = h.HedIdPeriodo,
                    FechaInicioPeriodo = h.HedFechaInicioPeriodo,
                    FechaFinPeriodo = h.HedFechaFinPeriodo
                })
                .FirstOrDefaultAsync();

            return periodoActual;
        }

        public async Task<List<RangoDescuento>> ConsultarRangosPorPeriodo(int idPeriodo)
        {
            List<RangoDescuento> rangos = await _db.RangoEnviosDescuentoPrps
                .AsNoTracking()
                .Include(r => r.RangoConceptoDescuentoPrps)
                    .ThenInclude(rc => rc.RcdIdConceptoNavigation)
                .Where(r => r.RedIdPeriodo == idPeriodo)
                .Select(r => new RangoDescuento
                {
                    IdRango = r.RedIdRango,
                    EnviosRequeridosMinimos = r.RedRangoDesde,
                    EnviosRequeridosMaximos = r.RedRangoHasta,
                    Cumplido = false, 
                    Conceptos = r.RangoConceptoDescuentoPrps.Select(rc => new ConceptoDescuentoDto
                    {
                        IdConcepto = rc.RcdIdConcepto,
                        NombreConcepto = rc.RcdIdConceptoNavigation.CdeNombreConcepto,
                        PorcentajeDescuento = rc.RcdPorcentajeDescuento
                    }).ToList()
                })
                .ToListAsync();

            return rangos;
        }

        #endregion

        #region ProcesamientoAutomatico
        /// <summary>
        /// Obtiene el período de ejecución de descuento automático que está <c>Pendiente</c>
        /// de procesar para una fecha de ejecución específica.
        /// </summary>
        /// <remarks>
        /// La consulta utiliza <paramref name="FechaEjecucion"/> para buscar registros cuyo
        /// <c>HedFechaFinPeriodo</c> coincida con la fecha actual del día. Este campo
        /// (<c>HedFechaFinPeriodo</c>) actúa como la llave de validación para asegurar
        /// que todos los datos de los usuarios (movimientos, montos) dentro del rango
        /// <c>[HedFechaInicioPeriodo, HedFechaFinPeriodo]</c> ya estén consolidados y listos para el cálculo.
        /// </remarks>
        /// <param name="FechaEjecucion">La fecha del día en que se está ejecutando el proceso automático.</param>
        /// <returns>El período pendiente de ejecución, o <c>null</c> si no se encuentra ninguno.</returns>
        public async Task<HistorialEjecucionDescuentoAutomaticoPrp?> ObtenerPeriodoEjecucion(DateTime FechaEjecucion, EnumEstadoHistorialEjecucion EstadoEjecucion)
        {
            DateTime fechaBase = FechaEjecucion.Date;

            return await _db.HistorialEjecucionDescuentoAutomaticoPrps
                .AsNoTracking()
                .Where(fecha =>
                fecha.HedFechaFinPeriodo.Date == fechaBase &&
                fecha.HedIdEstadoHistorialEjecucion == (short)EstadoEjecucion &&
                fecha.HedIdPeriodoNavigation.PedIdEstado == (short)EnumEstadoRangoDescuento.Aprobado
                )
                .FirstOrDefaultAsync();
        }

        public async Task LimpiarDescuentosExistentes(List<UsuarioConteoEnviosInterpay> ListaUsuario, HistorialEjecucionDescuentoAutomaticoPrp historialEjecucion)
        {
            if (ListaUsuario == null || ListaUsuario.Count == 0) return;

            List<long> idsClientes = [.. ListaUsuario.Select(x => x.IdPrepagoCliente)];
            string jsonIds = System.Text.Json.JsonSerializer.Serialize(idsClientes);

            MySqlParameter parametroJson = new("@p_JsonIds", MySqlDbType.JSON)
            {
                Value = jsonIds
            };

            MySqlParameter parametroUsuario = new("@p_Usuario", MySqlDbType.VarChar)
            {
                Value = "EventBridgeInterPay"
            };

            await _db.Database.ExecuteSqlRawAsync(
                "CALL SP_AuditarYLimpiarDescuentos(@p_JsonIds, @p_Usuario)",
                parametroJson, parametroUsuario
            );

            await ActualizarHistoricoEjecucionDescuentoAutomatico(historialEjecucion);
        }

        public async Task ActualizarHistoricoEjecucionDescuentoAutomatico(HistorialEjecucionDescuentoAutomaticoPrp Historial)
        {
            Historial.HedUsuarioEjecutor = "EventBridgeInterPay";

            _db.HistorialEjecucionDescuentoAutomaticoPrps.Update(Historial);
            await _db.SaveChangesAsync();
        }

        public async Task InsertarNuevosDescuentosAsync(List<DescuentoInterPayPrp> listaDescuentosNuevos)
        {
            if (listaDescuentosNuevos == null || listaDescuentosNuevos.Count == 0) return;

            await _db.DescuentoInterPayPrps.AddRangeAsync(listaDescuentosNuevos);
            await _db.SaveChangesAsync();
        }

        public async Task<ResponseConsultaDescuentosPaginado> ConsultarDescuentosIdCliente(PrepagoClientePrp cuentaPrepago, RequestPaginarDescuentos request)
        {

            ResponseCliente? infocliente = MapearInformacionCliente(cuentaPrepago);
            List<ResponseDescuento> descuentosConsultados = await ListarDescuentosxIdCliente(infocliente.IdCliente, request);
            int cantidadRegistros = CantidadDescuentosxIdCliente(infocliente.IdCliente);

            ResultadoPaginado<ResponseDescuento> listaPaginada = ResultadoPaginado<ResponseDescuento>.CrearPaginado(
                   descuentosConsultados,
                   request.NumeroPagina,
                   request.TamanoPagina,
                   cantidadRegistros);

            return new()
            {
                ListadoDescuentos = listaPaginada,
                Cliente = infocliente
            };
        }
        private static ResponseCliente MapearInformacionCliente(PrepagoClientePrp cuentaprepago)
        {
            string primerNombre = cuentaprepago.PpcIdClienteNavigation.CppPrimerNombre ?? string.Empty;
            string primerApellido = cuentaprepago.PpcIdClienteNavigation.CppPrimerApellido ?? string.Empty;
            string nombreCompleto = string.Format("{0} {1}", primerNombre, primerApellido).Trim();

            return new()
            {
                IdCliente = cuentaprepago.PpcIdPrepagoCliente,
                DocumentoCliente = cuentaprepago.PpcIdClienteNavigation.CppNumeroDocumento ?? string.Empty,
                NombreCliente = nombreCompleto
            };
        }
        #endregion

        #region NotificacionUsuarios
        public async Task InsertarUsuariosNotificaciones(List<NotificacionesUsuariosDescuentosPrp> usuarios)
        {
            _db.NotificacionesUsuariosDescuentosPrps.AddRange(usuarios);
            await _db.SaveChangesAsync();
        }

        public async Task<List<string>> ConsultarCorreosExistentes(List<string> correos)
        {
            return await _db.NotificacionesUsuariosDescuentosPrps
                .Where(u => correos.Contains(u.NudCorreo))
                .Select(u => u.NudCorreo)
                .AsNoTracking()
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<NotificacionesUsuariosDescuentosPrp>> ConsultarUsuariosANotificar(bool parametrizador)
        {
            IQueryable<NotificacionesUsuariosDescuentosPrp> query = _db.NotificacionesUsuariosDescuentosPrps
                              .Where(x => !string.IsNullOrEmpty(x.NudCorreo))
                              .AsNoTracking();

            query = query.Where(x =>
                string.IsNullOrEmpty(x.NudUsuarioRedCorreo) == !parametrizador
            );

            return await query.ToListAsync();
        }

        public async Task<List<NotificacionesUsuariosDescuentosPrp>> ConsultarListaUsuariosNotificacion()
        {
            return await _db.NotificacionesUsuariosDescuentosPrps
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<NotificacionesUsuariosDescuentosPrp?> ConsultarUsuarioRedParametrizador(string usuarioRed)
        {
            return await _db.NotificacionesUsuariosDescuentosPrps
                .Where(x => x.NudUsuarioRedCorreo == usuarioRed)
                .FirstOrDefaultAsync();
        }

        public async Task<NotificacionesUsuariosDescuentosPrp?> ConsultarExisteCorreoParametrizador(string correo)
        {
            return await _db.NotificacionesUsuariosDescuentosPrps
                .Where(x => string.Equals(x.NudCorreo, correo, StringComparison.OrdinalIgnoreCase))
                .FirstOrDefaultAsync();
        }

        public async Task CrearCorreoParametrizador(NotificacionesUsuariosDescuentosPrp correo)
        {
            _db.NotificacionesUsuariosDescuentosPrps.Add(correo);
            await _db.SaveChangesAsync();
        }

        public async Task ActualizarUsuarioRedParametrizador(NotificacionesUsuariosDescuentosPrp usuarioRed)
        {
            _db.NotificacionesUsuariosDescuentosPrps.Update(usuarioRed);
            await _db.SaveChangesAsync();
        }

        public async Task<List<NotificacionesUsuariosDescuentosPrp>> ConsultarTipoUsuarioANotificar()
        {
            return await _db.NotificacionesUsuariosDescuentosPrps
              .Where(x => !string.IsNullOrEmpty(x.NudCorreo) && !string.IsNullOrEmpty(x.NudUsuarioRedCorreo))
              .ToListAsync();
        }

        public async Task<int> EliminarUsuariosNotificacion(List<ushort> idsUsuariosNotificacion)
        {
            return await _db.NotificacionesUsuariosDescuentosPrps
                .Where(x => idsUsuariosNotificacion.Contains(x.NudIdNotificacionUsuario))
                .ExecuteDeleteAsync();
        }

        public async Task RegistrarAuditoriaUsuariosNotificaciones(AuditoriaNotificacionesUsuariosPrp auditoria)
        {
            _db.AuditoriaNotificacionesUsuariosPrps.Add(auditoria);
            await _db.SaveChangesAsync();
        }
        #endregion
    }
}