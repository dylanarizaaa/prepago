using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using _2.CajaInterContratosDatos.ModelosPrepago;

namespace _2.CajaInterContratosDatos.ModelosPrepago.Context;

public partial class PrepagoContext : DbContext
{
    public PrepagoContext()
    {
    }

    public PrepagoContext(DbContextOptions<PrepagoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditoriaDescuentoConceptoInterPayPrp> AuditoriaDescuentoConceptoInterPayPrps { get; set; }

    public virtual DbSet<AuditoriaDescuentoInterPayPrp> AuditoriaDescuentoInterPayPrps { get; set; }

    public virtual DbSet<ClientePrp> ClientePrps { get; set; }

    public virtual DbSet<ConceptoDescuentoPrp> ConceptoDescuentoPrps { get; set; }

    public virtual DbSet<DescuentoConceptoInterpayPrp> DescuentoConceptoInterpayPrps { get; set; }

    public virtual DbSet<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; }

    public virtual DbSet<DetalleMovimientosCaja> DetalleMovimientosCajas { get; set; }

    public virtual DbSet<EstadoHistorialEjecucionPrp> EstadoHistorialEjecucionPrps { get; set; }

    public virtual DbSet<EstadoMovimientoPrp> EstadoMovimientoPrps { get; set; }

    public virtual DbSet<EstadoPeriodoDescuentoPrp> EstadoPeriodoDescuentoPrps { get; set; }

    public virtual DbSet<FormaDescuentoPrp> FormaDescuentoPrps { get; set; }

    public virtual DbSet<HistorialDescargaPrp> HistorialDescargaPrps { get; set; }

    public virtual DbSet<HistorialEjecucionDescuentoAutomaticoPrp> HistorialEjecucionDescuentoAutomaticoPrps { get; set; }

    public virtual DbSet<InformeDescuentoCliente> InformeDescuentoClientes { get; set; }

    public virtual DbSet<MovimientoCajaInterpayPrp> MovimientoCajaInterpayPrps { get; set; }

    public virtual DbSet<MovimientoDetalleDescuentoPrp> MovimientoDetalleDescuentoPrps { get; set; }

    public virtual DbSet<MovimientoDetallePrp> MovimientoDetallePrps { get; set; }

    public virtual DbSet<MovimientoPrp> MovimientoPrps { get; set; }

    public virtual DbSet<PeriodoEnviosDescuentoPrp> PeriodoEnviosDescuentoPrps { get; set; }

    public virtual DbSet<PrepagoClientePrp> PrepagoClientePrps { get; set; }

    public virtual DbSet<RangoEnviosDescuentoPrp> RangoEnviosDescuentoPrps { get; set; }

    public virtual DbSet<ResumenMovimientosCliente> ResumenMovimientosClientes { get; set; }

    public virtual DbSet<SolicitudTransferenciaPrp> SolicitudTransferenciaPrps { get; set; }

    public virtual DbSet<TipoDescuentoPrp> TipoDescuentoPrps { get; set; }

    public virtual DbSet<TipoMovimientoPrp> TipoMovimientoPrps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditoriaDescuentoConceptoInterPayPrp>(entity =>
        {
            entity.HasKey(e => e.AdciIdDescuentoConceptoAuditoria).HasName("PRIMARY");

            entity.ToTable("AuditoriaDescuentoConceptoInterPay_PRP");

            entity.Property(e => e.AdciIdDescuentoConceptoAuditoria).HasColumnName("ADCI_IdDescuentoConceptoAuditoria");
            entity.Property(e => e.AdciFechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("ADCI_FechaCreacion");
            entity.Property(e => e.AdciFechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("ADCI_FechaModificacion");
            entity.Property(e => e.AdciFechaVigencia)
                .HasColumnType("datetime")
                .HasColumnName("ADCI_FechaVigencia");
            entity.Property(e => e.AdciIdConcepto).HasColumnName("ADCI_IdConcepto");
            entity.Property(e => e.AdciIdDescuento).HasColumnName("ADCI_IdDescuento");
            entity.Property(e => e.AdciIdDescuentoConcepto).HasColumnName("ADCI_IdDescuentoConcepto");
            entity.Property(e => e.AdciModificadoPor)
                .HasMaxLength(45)
                .HasColumnName("ADCI_ModificadoPor");
            entity.Property(e => e.AdciPorcentajeDescuento)
                .HasPrecision(10)
                .HasColumnName("ADCI_PorcentajeDescuento");
            entity.Property(e => e.AdciUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("ADCI_UsuarioCreacion");
        });

        modelBuilder.Entity<AuditoriaDescuentoInterPayPrp>(entity =>
        {
            entity.HasKey(e => e.AdipId).HasName("PRIMARY");

            entity.ToTable("AuditoriaDescuentoInterPay_PRP");

            entity.Property(e => e.AdipId).HasColumnName("ADIP_Id");
            entity.Property(e => e.AdipActa)
                .HasMaxLength(10)
                .HasColumnName("ADIP_Acta");
            entity.Property(e => e.AdipCantidadGuia).HasColumnName("ADIP_CantidadGuia");
            entity.Property(e => e.AdipFecha)
                .HasColumnType("datetime")
                .HasColumnName("ADIP_Fecha");
            entity.Property(e => e.AdipFechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("ADIP_FechaModificacion");
            entity.Property(e => e.AdipFechaVigencia)
                .HasColumnType("datetime")
                .HasColumnName("ADIP_FechaVigencia");
            entity.Property(e => e.AdipIdDescuento).HasColumnName("ADIP_IdDescuento");
            entity.Property(e => e.AdipIdPrepagoCliente).HasColumnName("ADIP_IdPrepagoCliente");
            entity.Property(e => e.AdipIdRango).HasColumnName("ADIP_IdRango");
            entity.Property(e => e.AdipIdTipoDescuento).HasColumnName("ADIP_IdTipoDescuento");
            entity.Property(e => e.AdipModificadoPor)
                .HasMaxLength(30)
                .HasColumnName("ADIP_ModificadoPor");
            entity.Property(e => e.AdipMonto).HasColumnName("ADIP_Monto");
            entity.Property(e => e.AdipUsuarioCreacion)
                .HasMaxLength(30)
                .HasColumnName("ADIP_UsuarioCreacion");
        });

        modelBuilder.Entity<ClientePrp>(entity =>
        {
            entity.HasKey(e => e.CppIdCliente).HasName("PRIMARY");

            entity.ToTable("Cliente_PRP");

            entity.HasIndex(e => new { e.CppIdTipoDocumento, e.CppNumeroDocumento }, "CPP_IdTipoDocumento").IsUnique();

            entity.Property(e => e.CppIdCliente).HasColumnName("CPP_IdCliente");
            entity.Property(e => e.CppCorreoElectronico)
                .HasMaxLength(200)
                .HasColumnName("CPP_CorreoElectronico");
            entity.Property(e => e.CppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("CPP_FechaCreacion");
            entity.Property(e => e.CppFechaModificacion)
                .HasColumnType("timestamp")
                .HasColumnName("CPP_FechaModificacion");
            entity.Property(e => e.CppIdTipoDocumento)
                .HasMaxLength(2)
                .HasColumnName("CPP_IdTipoDocumento");
            entity.Property(e => e.CppNumeroCelular)
                .HasMaxLength(12)
                .HasColumnName("CPP_NumeroCelular");
            entity.Property(e => e.CppNumeroDocumento)
                .HasMaxLength(20)
                .HasColumnName("CPP_NumeroDocumento");
            entity.Property(e => e.CppPrimerApellido)
                .HasMaxLength(100)
                .HasColumnName("CPP_PrimerApellido");
            entity.Property(e => e.CppPrimerNombre)
                .HasMaxLength(100)
                .HasColumnName("CPP_PrimerNombre");
            entity.Property(e => e.CppSegundoApellido)
                .HasMaxLength(100)
                .HasColumnName("CPP_SegundoApellido");
            entity.Property(e => e.CppSegundoNombre)
                .HasMaxLength(100)
                .HasColumnName("CPP_SegundoNombre");
            entity.Property(e => e.CppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("CPP_UsuarioCreacion");
            entity.Property(e => e.CppUsuarioModificacion)
                .HasMaxLength(50)
                .HasColumnName("CPP_UsuarioModificacion");
        });

        modelBuilder.Entity<ConceptoDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.CdeIdConcepto).HasName("PRIMARY");

            entity.ToTable("ConceptoDescuento_PRP");

            entity.HasIndex(e => e.CdeCodigoConcepto, "CDE_CodigoConcepto").IsUnique();

            entity.HasIndex(e => e.CdeNombreConcepto, "CDE_NombreConcepto").IsUnique();

            entity.Property(e => e.CdeIdConcepto).HasColumnName("CDE_IdConcepto");
            entity.Property(e => e.CdeActivo)
                .HasDefaultValueSql("'1'")
                .HasColumnName("CDE_Activo");
            entity.Property(e => e.CdeCodigoConcepto)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("CDE_CodigoConcepto");
            entity.Property(e => e.CdeDescripcionConcepto)
                .HasMaxLength(200)
                .HasColumnName("CDE_DescripcionConcepto");
            entity.Property(e => e.CdeFechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("CDE_FechaActualizacion");
            entity.Property(e => e.CdeFechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("CDE_FechaCreacion");
            entity.Property(e => e.CdeNombreConcepto)
                .HasMaxLength(100)
                .HasColumnName("CDE_NombreConcepto");
            entity.Property(e => e.CdrUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("CDR_UsuarioCreacion");
            entity.Property(e => e.CdrUsuarioModificacion)
                .HasMaxLength(45)
                .HasColumnName("CDR_UsuarioModificacion");
        });

        modelBuilder.Entity<DescuentoConceptoInterpayPrp>(entity =>
        {
            entity.HasKey(e => e.DciIdDescuentoConcepto).HasName("PRIMARY");

            entity.ToTable("DescuentoConceptoInterpay_PRP");

            entity.HasIndex(e => e.DciIdConcepto, "DCI_IdConcepto");

            entity.HasIndex(e => e.DciIdDescuento, "DCI_IdDescuento");

            entity.Property(e => e.DciIdDescuentoConcepto).HasColumnName("DCI_IdDescuentoConcepto");
            entity.Property(e => e.DciFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("DCI_FechaCreacion");
            entity.Property(e => e.DciFechaVigencia)
                .HasColumnType("datetime")
                .HasColumnName("DCI_FechaVigencia");
            entity.Property(e => e.DciIdConcepto).HasColumnName("DCI_IdConcepto");
            entity.Property(e => e.DciIdDescuento).HasColumnName("DCI_IdDescuento");
            entity.Property(e => e.DciPorcentajeDescuento)
                .HasPrecision(5)
                .HasColumnName("DCI_PorcentajeDescuento");
            entity.Property(e => e.DciUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("DCI_UsuarioCreacion");

            entity.HasOne(d => d.DciIdConceptoNavigation).WithMany(p => p.DescuentoConceptoInterpayPrps)
                .HasForeignKey(d => d.DciIdConcepto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DescuentoConceptoInterpay_PRP_ibfk_2");

            entity.HasOne(d => d.DciIdDescuentoNavigation).WithMany(p => p.DescuentoConceptoInterpayPrps)
                .HasForeignKey(d => d.DciIdDescuento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DescuentoConceptoInterpay_PRP_ibfk_1");
        });

        modelBuilder.Entity<DescuentoInterPayPrp>(entity =>
        {
            entity.HasKey(e => e.DipIdDescuento).HasName("PRIMARY");

            entity.ToTable("DescuentoInterPay_PRP");

            entity.HasIndex(e => e.DipIdPrepagoCliente, "DescuentoInterPay_Cliente_CFK");

            entity.HasIndex(e => e.DipIdRango, "DescuentoInterPay_RangoEnviosDescuento_FK_idx");

            entity.HasIndex(e => e.DipIdTipoDescuento, "DescuentoInterPay_TipoDescuento_FK_idx");

            entity.Property(e => e.DipIdDescuento).HasColumnName("DIP_IdDescuento");
            entity.Property(e => e.DipActa)
                .HasMaxLength(10)
                .HasColumnName("DIP_Acta");
            entity.Property(e => e.DipCantidadGuia).HasColumnName("DIP_CantidadGuia");
            entity.Property(e => e.DipFecha)
                .HasColumnType("datetime")
                .HasColumnName("DIP_Fecha");
            entity.Property(e => e.DipFechaVigencia)
                .HasColumnType("datetime")
                .HasColumnName("DIP_FechaVigencia");
            entity.Property(e => e.DipIdPrepagoCliente).HasColumnName("DIP_IdPrepagoCliente");
            entity.Property(e => e.DipIdRango).HasColumnName("DIP_IdRango");
            entity.Property(e => e.DipIdTipoDescuento).HasColumnName("DIP_IdTipoDescuento");
            entity.Property(e => e.DipMonto).HasColumnName("DIP_Monto");
            entity.Property(e => e.DipUsuarioCreacion)
                .HasMaxLength(30)
                .HasColumnName("DIP_UsuarioCreacion");

            entity.HasOne(d => d.DipIdPrepagoClienteNavigation).WithMany(p => p.DescuentoInterPayPrps)
                .HasForeignKey(d => d.DipIdPrepagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DescuentoInterPay_Cliente_CFK");

            entity.HasOne(d => d.DipIdRangoNavigation).WithMany(p => p.DescuentoInterPayPrps)
                .HasForeignKey(d => d.DipIdRango)
                .HasConstraintName("DescuentoInterPay_RangoEnviosDescuento_FK");

            entity.HasOne(d => d.DipIdTipoDescuentoNavigation).WithMany(p => p.DescuentoInterPayPrps)
                .HasForeignKey(d => d.DipIdTipoDescuento)
                .HasConstraintName("DescuentoInterPay_TipoDescuento_CFK");
        });

        modelBuilder.Entity<DetalleMovimientosCaja>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DetalleMovimientosCaja");

            entity.Property(e => e.DetallePago).HasColumnType("text");
            entity.Property(e => e.EmpNombreEstadoMovimientoPrp)
                .HasMaxLength(20)
                .HasColumnName("EMP_NombreEstadoMovimiento_PRP");
            entity.Property(e => e.FechaMovimiento).HasColumnType("datetime");
            entity.Property(e => e.IdAprobacion).HasMaxLength(20);
            entity.Property(e => e.IdTipoMovimiento).HasColumnName("IdTIpoMovimiento");
            entity.Property(e => e.IdTransaccion).HasMaxLength(20);
            entity.Property(e => e.IdentificacionCliente).HasMaxLength(20);
            entity.Property(e => e.Naturaleza)
                .HasMaxLength(7)
                .HasDefaultValueSql("''");
            entity.Property(e => e.NombreCliente).HasMaxLength(403);
            entity.Property(e => e.TipoIdentificacionCliente).HasMaxLength(2);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(50);
            entity.Property(e => e.Usuario).HasMaxLength(50);
            entity.Property(e => e.Valor).HasPrecision(10);
        });

        modelBuilder.Entity<EstadoHistorialEjecucionPrp>(entity =>
        {
            entity.HasKey(e => e.IdEstadoHistorial).HasName("PRIMARY");

            entity.ToTable("EstadoHistorialEjecucion_PRP");

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreEstado).HasMaxLength(45);
            entity.Property(e => e.UsuarioCreacion).HasMaxLength(45);
        });

        modelBuilder.Entity<EstadoMovimientoPrp>(entity =>
        {
            entity.HasKey(e => e.EmpIdEstadoMovimientoPrp).HasName("PRIMARY");

            entity.ToTable("EstadoMovimiento_PRP");

            entity.Property(e => e.EmpIdEstadoMovimientoPrp).HasColumnName("EMP_IdEstadoMovimiento_PRP");
            entity.Property(e => e.EmpActivoPrp).HasColumnName("EMP_Activo_PRP");
            entity.Property(e => e.EmpFechaCreacionPrp)
                .HasColumnType("timestamp")
                .HasColumnName("EMP_FechaCreacion_PRP");
            entity.Property(e => e.EmpNombreEstadoMovimientoPrp)
                .HasMaxLength(20)
                .HasColumnName("EMP_NombreEstadoMovimiento_PRP");
            entity.Property(e => e.EmpUsurioCreacionPrp)
                .HasMaxLength(50)
                .HasColumnName("EMP_UsurioCreacion_PRP");
        });

        modelBuilder.Entity<EstadoPeriodoDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.ErdIdEstado).HasName("PRIMARY");

            entity.ToTable("EstadoPeriodoDescuento_PRP");

            entity.Property(e => e.ErdIdEstado).HasColumnName("ERD_IdEstado");
            entity.Property(e => e.ErdFechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("ERD_FechaCreacion");
            entity.Property(e => e.ErdNombre)
                .HasMaxLength(50)
                .HasColumnName("ERD_Nombre");
            entity.Property(e => e.ErdUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("ERD_UsuarioCreacion");
        });

        modelBuilder.Entity<FormaDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.TadIdForma).HasName("PRIMARY");

            entity.ToTable("FormaDescuento_PRP");

            entity.Property(e => e.TadIdForma).HasColumnName("TAD_IdForma");
            entity.Property(e => e.TadFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("TAD_FechaCreacion");
            entity.Property(e => e.TadNombre)
                .HasMaxLength(50)
                .HasColumnName("TAD_Nombre");
            entity.Property(e => e.TadUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("TAD_UsuarioCreacion");
        });

        modelBuilder.Entity<HistorialDescargaPrp>(entity =>
        {
            entity.HasKey(e => e.HdpIdHistorialDescarga).HasName("PRIMARY");

            entity.ToTable("HistorialDescarga_PRP");

            entity.Property(e => e.HdpIdHistorialDescarga).HasColumnName("HDP_IdHistorialDescarga");
            entity.Property(e => e.HdpFechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("HDP_FechaCreacion");
            entity.Property(e => e.HdpNombreArchivo)
                .HasMaxLength(100)
                .HasColumnName("HDP_NombreArchivo");
            entity.Property(e => e.HdpTipoArchivo)
                .HasMaxLength(50)
                .HasColumnName("HDP_TipoArchivo");
            entity.Property(e => e.HdpUsuarioDescarga)
                .HasMaxLength(50)
                .HasColumnName("HDP_UsuarioDescarga");
        });

        modelBuilder.Entity<InformeDescuentoCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("InformeDescuentoCliente");

            entity.Property(e => e.DescuentoFlete).HasPrecision(18, 2);
            entity.Property(e => e.DescuentoPagoEnCasa).HasPrecision(18, 2);
            entity.Property(e => e.FechaFinalDescuento).HasColumnType("datetime");
            entity.Property(e => e.FechaInicialDescuento).HasColumnType("datetime");
            entity.Property(e => e.NombreCliente).HasMaxLength(403);
            entity.Property(e => e.NumeroIdentificacion).HasMaxLength(20);
            entity.Property(e => e.Origen).HasMaxLength(15);
            entity.Property(e => e.RangoDescuento).HasMaxLength(100);
            entity.Property(e => e.TipoDescuento).HasMaxLength(100);
            entity.Property(e => e.Estado).HasMaxLength(15);
        });

        modelBuilder.Entity<HistorialEjecucionDescuentoAutomaticoPrp>(entity =>
        {
            entity.HasKey(e => e.HedId).HasName("PRIMARY");

            entity.ToTable("HistorialEjecucionDescuentoAutomatico_PRP");

            entity.HasIndex(e => e.HedIdEstadoHistorialEjecucion, "fk_estadoHistorial_idx");

            entity.HasIndex(e => e.HedIdPeriodo, "fk_idPeriodoEnvios_idx");

            entity.Property(e => e.HedId).HasColumnName("HED_Id");
            entity.Property(e => e.HedFechaFinEjecucion)
                .HasColumnType("datetime")
                .HasColumnName("HED_FechaFinEjecucion");
            entity.Property(e => e.HedFechaFinPeriodo)
                .HasColumnType("datetime")
                .HasColumnName("HED_FechaFinPeriodo");
            entity.Property(e => e.HedFechaInicioEjecucion)
                .HasColumnType("datetime")
                .HasColumnName("HED_FechaInicioEjecucion");
            entity.Property(e => e.HedFechaInicioPeriodo)
                .HasColumnType("datetime")
                .HasColumnName("HED_FechaInicioPeriodo");
            entity.Property(e => e.HedIdEstadoHistorialEjecucion).HasColumnName("HED_IdEstadoHistorialEjecucion");
            entity.Property(e => e.HedIdPeriodo).HasColumnName("HED_IdPeriodo");
            entity.Property(e => e.HedRegistrosProcesados).HasColumnName("HED_RegistrosProcesados");
            entity.Property(e => e.HedUsuarioEjecutor)
                .HasMaxLength(50)
                .HasDefaultValueSql("'EventBridgeInterPay'")
                .HasColumnName("HED_UsuarioEjecutor");

            entity.HasOne(d => d.HedIdEstadoHistorialEjecucionNavigation).WithMany(p => p.HistorialEjecucionDescuentoAutomaticoPrps)
                .HasForeignKey(d => d.HedIdEstadoHistorialEjecucion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_idEstadoHistorial");

            entity.HasOne(d => d.HedIdPeriodoNavigation).WithMany(p => p.HistorialEjecucionDescuentoAutomaticoPrps)
                .HasForeignKey(d => d.HedIdPeriodo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_idPeriodoEnvios");
        });

        modelBuilder.Entity<MovimientoCajaInterpayPrp>(entity =>
        {
            entity.HasKey(e => e.MciIdMovimientoCaja).HasName("PRIMARY");

            entity.ToTable("MovimientoCajaInterpay_PRP");

            entity.HasIndex(e => e.MciIdMovimiento, "FK_MovimientoCajaInterPay_PRP_Movimiento_PRP_idx");

            entity.HasIndex(e => e.MciIdPrepagoCliente, "FK_MovimientoCajaInterPay_PRP_PrepagoCliente_PRP_idx");

            entity.HasIndex(e => e.MciIdTipoMovimiento, "FK_MovimientoCajaInterPay_PRP_TipoMovimiento_PRP_idx");

            entity.Property(e => e.MciIdMovimientoCaja).HasColumnName("MCI_IdMovimientoCaja");
            entity.Property(e => e.MciFecha)
                .HasColumnType("datetime")
                .HasColumnName("MCI_Fecha");
            entity.Property(e => e.MciIdMovimiento).HasColumnName("MCI_IdMovimiento");
            entity.Property(e => e.MciIdPrepagoCliente).HasColumnName("MCI_IdPrepagoCliente");
            entity.Property(e => e.MciIdTipoMovimiento).HasColumnName("MCI_IdTipoMovimiento");
            entity.Property(e => e.MciUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("MCI_UsuarioCreacion");
            entity.Property(e => e.MciValorEgreso)
                .HasPrecision(10)
                .HasColumnName("MCI_Valor_Egreso");
            entity.Property(e => e.MciValorIngreso)
                .HasPrecision(10)
                .HasColumnName("MCI_Valor_Ingreso");

            entity.HasOne(d => d.MciIdMovimientoNavigation).WithMany(p => p.MovimientoCajaInterpayPrps)
                .HasForeignKey(d => d.MciIdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoCajaInterPay_PRP_Movimiento_PRP");

            entity.HasOne(d => d.MciIdPrepagoClienteNavigation).WithMany(p => p.MovimientoCajaInterpayPrps)
                .HasForeignKey(d => d.MciIdPrepagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoCajaInterPay_PRP_PrepagoCliente_PRP");

            entity.HasOne(d => d.MciIdTipoMovimientoNavigation).WithMany(p => p.MovimientoCajaInterpayPrps)
                .HasForeignKey(d => d.MciIdTipoMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoCajaInterPay_PRP_TipoMovimiento_PRP");
        });

        modelBuilder.Entity<MovimientoDetalleDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.MppddIdMovimientoDetalleDescuento).HasName("PRIMARY");

            entity.ToTable("MovimientoDetalleDescuento_PRP");

            entity.HasIndex(e => e.MppddIdMovimientoDetalle, "IX_MovimientoDetalleDescuento_PRP_MPPDD_IdMovimientoDetalle");

            entity.Property(e => e.MppddIdMovimientoDetalleDescuento).HasColumnName("MPPDD_IdMovimientoDetalleDescuento");
            entity.Property(e => e.MppddFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("MPPDD_FechaCreacion");
            entity.Property(e => e.MppddIdMovimientoDetalle).HasColumnName("MPPDD_IdMovimientoDetalle");
            entity.Property(e => e.MppddPorcentaje)
                .HasPrecision(5)
                .HasColumnName("MPPDD_Porcentaje");
            entity.Property(e => e.MppddTipoDescuento)
                .HasMaxLength(50)
                .HasColumnName("MPPDD_TipoDescuento");
            entity.Property(e => e.MppddUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("MPPDD_UsuarioCreacion");

            entity.HasOne(d => d.MppddIdMovimientoDetalleNavigation).WithMany(p => p.MovimientoDetalleDescuentoPrps)
                .HasForeignKey(d => d.MppddIdMovimientoDetalle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalleDescuento_PRP_MovimientoDetalle_PRP");
        });

        modelBuilder.Entity<MovimientoDetallePrp>(entity =>
        {
            entity.HasKey(e => e.MppdIdMovimientoDetalle).HasName("PRIMARY");

            entity.ToTable("MovimientoDetalle_PRP");

            entity.HasIndex(e => e.MppdIdLineaProducto, "FK_MovimientoDetalle_PRP_LineaProducto_PRP");

            entity.HasIndex(e => e.MppIdMovimiento, "IX_MovimientoDetalle_PRP_MPP_IdMovimiento");

            entity.Property(e => e.MppdIdMovimientoDetalle).HasColumnName("MPPD_IdMovimientoDetalle");
            entity.Property(e => e.MppIdMovimiento).HasColumnName("MPP_IdMovimiento");
            entity.Property(e => e.MppdCodigoProducto)
                .HasMaxLength(50)
                .HasColumnName("MPPD_CodigoProducto");
            entity.Property(e => e.MppdFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("MPPD_FechaCreacion");
            entity.Property(e => e.MppdIdLineaProducto).HasColumnName("MPPD_IdLineaProducto");
            entity.Property(e => e.MppdUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("MPPD_UsuarioCreacion");
            entity.Property(e => e.MppdValorFinal)
                .HasPrecision(12)
                .HasColumnName("MPPD_ValorFinal");
            entity.Property(e => e.MppdValorOriginal)
                .HasPrecision(12)
                .HasColumnName("MPPD_ValorOriginal");

            entity.HasOne(d => d.MppIdMovimientoNavigation).WithMany(p => p.MovimientoDetallePrps)
                .HasForeignKey(d => d.MppIdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalle_PRP_Movimiento_PRP");
        });

        modelBuilder.Entity<MovimientoPrp>(entity =>
        {
            entity.HasKey(e => e.MppIdMovimiento).HasName("PRIMARY");

            entity.ToTable("Movimiento_PRP");

            entity.HasIndex(e => e.MppIdPrePagoCliente, "MPP_IdPrePagoCliente");

            entity.HasIndex(e => e.MppIdTipoMovimiento, "MPP_IdTipoMovimiento");

            entity.Property(e => e.MppIdMovimiento).HasColumnName("MPP_IdMovimiento");
            entity.Property(e => e.MppBancoTransferencia)
                .HasMaxLength(50)
                .HasColumnName("MPP_BancoTransferencia");
            entity.Property(e => e.MppClienteTransferencia)
                .HasMaxLength(200)
                .HasColumnName("MPP_ClienteTransferencia");
            entity.Property(e => e.MppDescripcion)
                .HasMaxLength(100)
                .HasColumnName("MPP_Descripcion");
            entity.Property(e => e.MppDescripcionCorta)
                .HasMaxLength(50)
                .HasColumnName("MPP_DescripcionCorta");
            entity.Property(e => e.MppDetallePago)
                .HasColumnType("text")
                .HasColumnName("MPP_DetallePago");
            entity.Property(e => e.MppDocumentoClienteTransferencia)
                .HasMaxLength(20)
                .HasColumnName("MPP_DocumentoClienteTransferencia");
            entity.Property(e => e.MppFecha)
                .HasColumnType("timestamp")
                .HasColumnName("MPP_Fecha");
            entity.Property(e => e.MppFranquiciaAprobacion)
                .HasMaxLength(100)
                .HasColumnName("MPP_FranquiciaAprobacion");
            entity.Property(e => e.MppIdAplicacion).HasColumnName("MPP_IdAplicacion");
            entity.Property(e => e.MppIdMovimientoReverso).HasColumnName("MPP_IdMovimientoReverso");
            entity.Property(e => e.MppIdPrePagoCliente).HasColumnName("MPP_IdPrePagoCliente");
            entity.Property(e => e.MppIdTipoMovimiento).HasColumnName("MPP_IdTipoMovimiento");
            entity.Property(e => e.MppMotivoRechazo)
                .HasMaxLength(200)
                .HasColumnName("MPP_MotivoRechazo");
            entity.Property(e => e.MppNumeroAprobacion)
                .HasMaxLength(20)
                .HasColumnName("MPP_NumeroAprobacion");
            entity.Property(e => e.MppNumeroCuentaTransferencia)
                .HasMaxLength(200)
                .HasColumnName("MPP_NumeroCuentaTransferencia");
            entity.Property(e => e.MppReportadoAcajaBanco)
                .HasDefaultValueSql("b'0'")
                .HasColumnType("bit(1)")
                .HasColumnName("MPP_ReportadoACajaBanco");
            entity.Property(e => e.MppTipoCuentaTransferencia)
                .HasMaxLength(20)
                .HasColumnName("MPP_TipoCuentaTransferencia");
            entity.Property(e => e.MppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("MPP_UsuarioCreacion");
            entity.Property(e => e.MppValor)
                .HasPrecision(10)
                .HasColumnName("MPP_Valor");
            entity.Property(e => e.MppValorOriginal)
                .HasPrecision(10)
                .HasComment("Valor original Inter Pay completo sin descuento")
                .HasColumnName("MPP_ValorOriginal");

            entity.HasOne(d => d.MppIdPrePagoClienteNavigation).WithMany(p => p.MovimientoPrps)
                .HasForeignKey(d => d.MppIdPrePagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Movimiento_PRP_ibfk_2");

            entity.HasOne(d => d.MppIdTipoMovimientoNavigation).WithMany(p => p.MovimientoPrps)
                .HasForeignKey(d => d.MppIdTipoMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Movimiento_PRP_ibfk_1");
        });

        modelBuilder.Entity<PeriodoEnviosDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.PedIdPeriodo).HasName("PRIMARY");

            entity.ToTable("PeriodoEnviosDescuento_PRP");

            entity.HasIndex(e => e.PedIdEstado, "FK_PED_Estado");

            entity.HasIndex(e => e.PedIdForma, "PED_IdForma");

            entity.Property(e => e.PedIdPeriodo).HasColumnName("PED_IdPeriodo");
            entity.Property(e => e.PedFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("PED_FechaCreacion");
            entity.Property(e => e.PedFechaFin)
                .HasColumnType("datetime")
                .HasColumnName("PED_FechaFin");
            entity.Property(e => e.PedFechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("PED_FechaInicio");
            entity.Property(e => e.PedFechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("PED_FechaModificacion");
            entity.Property(e => e.PedIdEstado).HasColumnName("PED_IdEstado");
            entity.Property(e => e.PedIdForma).HasColumnName("PED_IdForma");
            entity.Property(e => e.PedObservacion)
                .HasMaxLength(500)
                .HasColumnName("PED_Observacion");
            entity.Property(e => e.PedUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("PED_UsuarioCreacion");
            entity.Property(e => e.PedUsuarioModificacion)
                .HasMaxLength(45)
                .HasColumnName("PED_UsuarioModificacion");

            entity.HasOne(d => d.PedIdEstadoNavigation).WithMany(p => p.PeriodoEnviosDescuentoPrps)
                .HasForeignKey(d => d.PedIdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PED_Estado");

            entity.HasOne(d => d.PedIdFormaNavigation).WithMany(p => p.PeriodoEnviosDescuentoPrps)
                .HasForeignKey(d => d.PedIdForma)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PeriodoEnviosDescuento_PRP_ibfk_2");
        });

        modelBuilder.Entity<PrepagoClientePrp>(entity =>
        {
            entity.HasKey(e => e.PpcIdPrepagoCliente).HasName("PRIMARY");

            entity.ToTable("PrepagoCliente_PRP");

            entity.HasIndex(e => new { e.PpcIdCliente, e.PpcIdTipoPrepago }, "PPC_IdCliente").IsUnique();

            entity.HasIndex(e => e.PpcIdEstadoPrepago, "PPC_IdEstadoPrepago");

            entity.HasIndex(e => e.PpcIdTipoPrepago, "PPC_IdTipoPrepago");

            entity.Property(e => e.PpcIdPrepagoCliente).HasColumnName("PPC_IdPrepagoCliente");
            entity.Property(e => e.PpcIdCliente).HasColumnName("PPC_IdCliente");
            entity.Property(e => e.PpcIdEstadoPrepago).HasColumnName("PPC_IdEstadoPrepago");
            entity.Property(e => e.PpcIdTipoPrepago).HasColumnName("PPC_IdTipoPrepago");
            entity.Property(e => e.PpcIuc)
                .HasMaxLength(10)
                .HasColumnName("PPC_IUC");

            entity.HasOne(d => d.PpcIdClienteNavigation).WithMany(p => p.PrepagoClientePrps)
                .HasForeignKey(d => d.PpcIdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PrepagoCliente_PRP_ibfk_1");
        });

        modelBuilder.Entity<RangoEnviosDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.RedIdRango).HasName("PRIMARY");

            entity.ToTable("RangoEnviosDescuento_PRP");

            entity.HasIndex(e => e.RedIdPeriodo, "RED_IdPeriodo");

            entity.Property(e => e.RedIdRango).HasColumnName("RED_IdRango");
            entity.Property(e => e.RedFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("RED_FechaCreacion");
            entity.Property(e => e.RedFechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("RED_FechaModificacion");
            entity.Property(e => e.RedIdPeriodo).HasColumnName("RED_IdPeriodo");
            entity.Property(e => e.RedRangoDesde).HasColumnName("RED_RangoDesde");
            entity.Property(e => e.RedRangoDesdePromedio)
                .HasPrecision(5)
                .HasColumnName("RED_RangoDesdePromedio");
            entity.Property(e => e.RedRangoHasta).HasColumnName("RED_RangoHasta");
            entity.Property(e => e.RedRangoHastaPromedio)
                .HasPrecision(5)
                .HasColumnName("RED_RangoHastaPromedio");
            entity.Property(e => e.RedUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("RED_UsuarioCreacion");
            entity.Property(e => e.RedUsuarioModificacion)
                .HasMaxLength(45)
                .HasColumnName("RED_UsuarioModificacion");

            entity.HasOne(d => d.RedIdPeriodoNavigation).WithMany(p => p.RangoEnviosDescuentoPrps)
                .HasForeignKey(d => d.RedIdPeriodo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RangoEnviosDescuento_PRP_ibfk_1");
        });

        modelBuilder.Entity<ResumenMovimientosCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ResumenMovimientosCliente");

            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(403)
                .HasColumnName("Nombre_Completo");
            entity.Property(e => e.NumeroDocumento).HasMaxLength(20);
            entity.Property(e => e.TotalEgresos).HasPrecision(32);
            entity.Property(e => e.TotalGeneral).HasPrecision(33);
            entity.Property(e => e.TotalIngresos).HasPrecision(32);
        });

        modelBuilder.Entity<SolicitudTransferenciaPrp>(entity =>
        {
            entity.HasKey(e => e.StpIdSolicitudTransferencia).HasName("PRIMARY");

            entity.ToTable("SolicitudTransferencia_PRP");

            entity.HasIndex(e => e.StpIdEstadoMovimiento, "STP_IdEstadoMovimiento");

            entity.HasIndex(e => e.StpIdMovimiento, "STP_IdMovimiento");

            entity.HasIndex(e => e.StpIdPrePagoCliente, "STP_IdPrePagoCliente");

            entity.Property(e => e.StpIdSolicitudTransferencia).HasColumnName("STP_IdSolicitudTransferencia");
            entity.Property(e => e.StpBancoTransferencia)
                .HasMaxLength(50)
                .HasColumnName("STP_BancoTransferencia");
            entity.Property(e => e.StpClienteTransferencia)
                .HasMaxLength(200)
                .HasColumnName("STP_ClienteTransferencia");
            entity.Property(e => e.StpDocumentoClienteTransferencia)
                .HasMaxLength(20)
                .HasColumnName("STP_DocumentoClienteTransferencia");
            entity.Property(e => e.StpFechaPago)
                .HasColumnType("timestamp")
                .HasColumnName("STP_FechaPago");
            entity.Property(e => e.StpFechaSolicitud)
                .HasColumnType("timestamp")
                .HasColumnName("STP_FechaSolicitud");
            entity.Property(e => e.StpIdEstadoMovimiento).HasColumnName("STP_IdEstadoMovimiento");
            entity.Property(e => e.StpIdMovimiento).HasColumnName("STP_IdMovimiento");
            entity.Property(e => e.StpIdPrePagoCliente).HasColumnName("STP_IdPrePagoCliente");
            entity.Property(e => e.StpIdSolicitudCpx)
                .HasMaxLength(20)
                .HasColumnName("STP_IdSolicitudCPX");
            entity.Property(e => e.StpNumeroCuentaTransferencia)
                .HasMaxLength(200)
                .HasColumnName("STP_NumeroCuentaTransferencia");
            entity.Property(e => e.StpTipoCuentaTransferencia)
                .HasMaxLength(20)
                .HasColumnName("STP_TipoCuentaTransferencia");
            entity.Property(e => e.StpValor)
                .HasPrecision(10)
                .HasColumnName("STP_Valor");

            entity.HasOne(d => d.StpIdEstadoMovimientoNavigation).WithMany(p => p.SolicitudTransferenciaPrps)
                .HasForeignKey(d => d.StpIdEstadoMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SolicitudTransferencia_PRP_ibfk_3");

            entity.HasOne(d => d.StpIdMovimientoNavigation).WithMany(p => p.SolicitudTransferenciaPrps)
                .HasForeignKey(d => d.StpIdMovimiento)
                .HasConstraintName("SolicitudTransferencia_PRP_ibfk_2");

            entity.HasOne(d => d.StpIdPrePagoClienteNavigation).WithMany(p => p.SolicitudTransferenciaPrps)
                .HasForeignKey(d => d.StpIdPrePagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SolicitudTransferencia_PRP_ibfk_1");
        });

        modelBuilder.Entity<TipoDescuentoPrp>(entity =>
        {
            entity.HasKey(e => e.TdIdTipoDescuento).HasName("PRIMARY");

            entity.ToTable("TipoDescuento_PRP");

            entity.Property(e => e.TdIdTipoDescuento).HasColumnName("TD_IdTipoDescuento");
            entity.Property(e => e.TdCreadoPor)
                .HasMaxLength(50)
                .HasColumnName("TD_CreadoPor");
            entity.Property(e => e.TdFechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("TD_FechaCreacion");
            entity.Property(e => e.TdNombre)
                .HasMaxLength(50)
                .HasColumnName("TD_Nombre");
        });

        modelBuilder.Entity<TipoMovimientoPrp>(entity =>
        {
            entity.HasKey(e => e.TmppIdTipoMovimiento).HasName("PRIMARY");

            entity.ToTable("TipoMovimiento_PRP");

            entity.HasIndex(e => e.TmppIdTipoMovimientoContable, "TMPP_IdTipoMovimientoContable");

            entity.HasIndex(e => e.TmppIdTipoMovimientoCajaInterPay, "TipoMovimientoContable_PRP_ibfk_1_idx");

            entity.Property(e => e.TmppIdTipoMovimiento).HasColumnName("TMPP_IdTipoMovimiento");
            entity.Property(e => e.TmppActivo).HasColumnName("TMPP_Activo");
            entity.Property(e => e.TmppDescripcion)
                .HasMaxLength(50)
                .HasColumnName("TMPP_Descripcion");
            entity.Property(e => e.TmppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("TMPP_FechaCreacion");
            entity.Property(e => e.TmppGrupo)
                .HasMaxLength(50)
                .HasColumnName("TMPP_Grupo");
            entity.Property(e => e.TmppIdTipoMovimientoCajaInterPay).HasColumnName("TMPP_IdTipoMovimientoCajaInterPay");
            entity.Property(e => e.TmppIdTipoMovimientoContable).HasColumnName("TMPP_IdTipoMovimientoContable");
            entity.Property(e => e.TmppNombre)
                .HasMaxLength(50)
                .HasColumnName("TMPP_Nombre");
            entity.Property(e => e.TmppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("TMPP_UsuarioCreacion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
