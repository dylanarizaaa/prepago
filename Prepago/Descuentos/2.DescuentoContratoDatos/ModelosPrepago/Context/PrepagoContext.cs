using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using _2.DescuentoContratoDatos.ModelosPrepago;

namespace _2.DescuentoContratoDatos.ModelosPrepago.Context;

public partial class PrepagoContext : DbContext
{
    public PrepagoContext()
    {
    }

    public PrepagoContext(DbContextOptions<PrepagoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccionesAuditoriaPrp> AccionesAuditoriaPrps { get; set; }

    public virtual DbSet<AuditoriaDescuentoConceptoInterPayPrp> AuditoriaDescuentoConceptoInterPayPrps { get; set; }

    public virtual DbSet<AuditoriaDescuentoInterPayPrp> AuditoriaDescuentoInterPayPrps { get; set; }

    public virtual DbSet<AuditoriaNotificacionesUsuariosPrp> AuditoriaNotificacionesUsuariosPrps { get; set; }

    public virtual DbSet<ClientePrp> ClientePrps { get; set; }

    public virtual DbSet<ConceptoDescuentoPrp> ConceptoDescuentoPrps { get; set; }

    public virtual DbSet<DescuentoConceptoInterpayPrp> DescuentoConceptoInterpayPrps { get; set; }

    public virtual DbSet<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; }

    public virtual DbSet<EstadoHistorialEjecucionPrp> EstadoHistorialEjecucionPrps { get; set; }

    public virtual DbSet<EstadoPeriodoDescuentoPrp> EstadoPeriodoDescuentoPrps { get; set; }

    public virtual DbSet<EstadoPrepagoPrp> EstadoPrepagoPrps { get; set; }

    public virtual DbSet<FormaDescuentoPrp> FormaDescuentoPrps { get; set; }

    public virtual DbSet<HistorialEjecucionDescuentoAutomaticoPrp> HistorialEjecucionDescuentoAutomaticoPrps { get; set; }

    public virtual DbSet<NotificacionesUsuariosDescuentosPrp> NotificacionesUsuariosDescuentosPrps { get; set; }

    public virtual DbSet<ParametrosPrepagoPrp> ParametrosPrepagoPrps { get; set; }

    public virtual DbSet<PeriodoEnviosDescuentoPrp> PeriodoEnviosDescuentoPrps { get; set; }

    public virtual DbSet<PrepagoClientePrp> PrepagoClientePrps { get; set; }

    public virtual DbSet<RangoConceptoDescuentoPrp> RangoConceptoDescuentoPrps { get; set; }

    public virtual DbSet<RangoEnviosDescuentoPrp> RangoEnviosDescuentoPrps { get; set; }

    public virtual DbSet<TipoDescuentoPrp> TipoDescuentoPrps { get; set; }

    public virtual DbSet<TipoDocumentoPrp> TipoDocumentoPrps { get; set; }

    public virtual DbSet<TipoPrepagoPrp> TipoPrepagoPrps { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccionesAuditoriaPrp>(entity =>
        {
            entity.HasKey(e => e.AaIdAccion).HasName("PRIMARY");

            entity.ToTable("AccionesAuditoria_PRP");

            entity.Property(e => e.AaIdAccion).HasColumnName("AA_IdAccion");
            entity.Property(e => e.AaCreadoPor)
                .HasMaxLength(50)
                .HasColumnName("AA_CreadoPor");
            entity.Property(e => e.AaFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("AA_FechaCreacion");
            entity.Property(e => e.AaNombre)
                .HasMaxLength(50)
                .HasColumnName("AA_Nombre");
        });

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

        modelBuilder.Entity<AuditoriaNotificacionesUsuariosPrp>(entity =>
        {
            entity.HasKey(e => e.AnuIdAuditoria).HasName("PRIMARY");

            entity.ToTable("AuditoriaNotificacionesUsuarios_PRP");

            entity.HasIndex(e => e.AnuIdAccion, "idx_ANU_IdAccion");

            entity.Property(e => e.AnuIdAuditoria).HasColumnName("ANU_IdAuditoria");
            entity.Property(e => e.AnuFechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("ANU_FechaModificacion");
            entity.Property(e => e.AnuIdAccion).HasColumnName("ANU_IdAccion");
            entity.Property(e => e.AnuModificadoPor)
                .HasMaxLength(50)
                .HasColumnName("ANU_ModificadoPor");
            entity.Property(e => e.AnuTexto)
                .HasMaxLength(500)
                .HasColumnName("ANU_Texto");

            entity.HasOne(d => d.AnuIdAccionNavigation).WithMany(p => p.AuditoriaNotificacionesUsuariosPrps)
                .HasForeignKey(d => d.AnuIdAccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ANU_AccionAuditoria");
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

            entity.HasOne(d => d.CppIdTipoDocumentoNavigation).WithMany(p => p.ClientePrps)
                .HasForeignKey(d => d.CppIdTipoDocumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Cliente_PRP_ibfk_1");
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

        modelBuilder.Entity<EstadoPrepagoPrp>(entity =>
        {
            entity.HasKey(e => e.EppIdEstadoPrepago).HasName("PRIMARY");

            entity.ToTable("EstadoPrepago_PRP");

            entity.Property(e => e.EppIdEstadoPrepago).HasColumnName("EPP_IdEstadoPrepago");
            entity.Property(e => e.EppActivo).HasColumnName("EPP_Activo");
            entity.Property(e => e.EppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("EPP_FechaCreacion");
            entity.Property(e => e.EppNombre)
                .HasMaxLength(50)
                .HasColumnName("EPP_Nombre");
            entity.Property(e => e.EppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("EPP_UsuarioCreacion");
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

        modelBuilder.Entity<NotificacionesUsuariosDescuentosPrp>(entity =>
        {
            entity.HasKey(e => e.NudIdNotificacionUsuario).HasName("PRIMARY");

            entity.ToTable("NotificacionesUsuariosDescuentos_PRP");

            entity.Property(e => e.NudIdNotificacionUsuario).HasColumnName("NUD_IdNotificacionUsuario");
            entity.Property(e => e.NudCorreo)
                .HasMaxLength(100)
                .HasColumnName("NUD_Correo");
            entity.Property(e => e.NudFechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("NUD_FechaActualizacion");
            entity.Property(e => e.NudFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("NUD_FechaCreacion");
            entity.Property(e => e.NudUsuarioActualizacion)
                .HasMaxLength(50)
                .HasColumnName("NUD_UsuarioActualizacion");
            entity.Property(e => e.NudUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("NUD_UsuarioCreacion");
            entity.Property(e => e.NudUsuarioRedCorreo)
                .HasMaxLength(50)
                .HasColumnName("NUD_UsuarioRedCorreo");
        });

        modelBuilder.Entity<ParametrosPrepagoPrp>(entity =>
        {
            entity.HasKey(e => e.PprIdParametro).HasName("PRIMARY");

            entity.ToTable("ParametrosPrepago_PRP");

            entity.Property(e => e.PprIdParametro)
                .HasMaxLength(50)
                .HasColumnName("PPR_IdParametro");
            entity.Property(e => e.PprDescripcion)
                .HasMaxLength(200)
                .HasColumnName("PPR_Descripcion");
            entity.Property(e => e.PprFecha)
                .HasColumnType("timestamp")
                .HasColumnName("PPR_Fecha");
            entity.Property(e => e.PprUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("PPR_UsuarioCreacion");
            entity.Property(e => e.PprValorParametro)
                .HasMaxLength(200)
                .HasColumnName("PPR_ValorParametro");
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

            entity.HasOne(d => d.PpcIdEstadoPrepagoNavigation).WithMany(p => p.PrepagoClientePrps)
                .HasForeignKey(d => d.PpcIdEstadoPrepago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PrepagoCliente_PRP_ibfk_3");

            entity.HasOne(d => d.PpcIdTipoPrepagoNavigation).WithMany(p => p.PrepagoClientePrps)
                .HasForeignKey(d => d.PpcIdTipoPrepago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PrepagoCliente_PRP_ibfk_2");
        });

        modelBuilder.Entity<RangoConceptoDescuentoPrp>(entity =>
        {
            entity.HasKey(e => new { e.RcdIdConcepto, e.RcdIdRango }).HasName("PRIMARY");

            entity.ToTable("RangoConceptoDescuento_PRP");

            entity.HasIndex(e => e.RcdIdRango, "RCD_IdRango");

            entity.Property(e => e.RcdIdConcepto)
                .ValueGeneratedOnAdd()
                .HasColumnName("RCD_IdConcepto");
            entity.Property(e => e.RcdIdRango).HasColumnName("RCD_IdRango");
            entity.Property(e => e.RcdFechaCreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("RCD_FechaCreacion");
            entity.Property(e => e.RcdFechaModificacion)
                .HasColumnType("datetime")
                .HasColumnName("RCD_FechaModificacion");
            entity.Property(e => e.RcdPorcentajeDescuento)
                .HasPrecision(5)
                .HasColumnName("RCD_PorcentajeDescuento");
            entity.Property(e => e.RcdUsuarioCreacion)
                .HasMaxLength(45)
                .HasColumnName("RCD_UsuarioCreacion");
            entity.Property(e => e.RcdUsuarioModificacion)
                .HasMaxLength(45)
                .HasColumnName("RCD_UsuarioModificacion");

            entity.HasOne(d => d.RcdIdConceptoNavigation).WithMany(p => p.RangoConceptoDescuentoPrps)
                .HasForeignKey(d => d.RcdIdConcepto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RangoConceptoDescuento_PRP_ibfk_2");

            entity.HasOne(d => d.RcdIdRangoNavigation).WithMany(p => p.RangoConceptoDescuentoPrps)
                .HasForeignKey(d => d.RcdIdRango)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RangoConceptoDescuento_PRP_ibfk_1");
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

        modelBuilder.Entity<TipoDocumentoPrp>(entity =>
        {
            entity.HasKey(e => e.TdppIdTipoDocumento).HasName("PRIMARY");

            entity.ToTable("TipoDocumento_PRP");

            entity.Property(e => e.TdppIdTipoDocumento)
                .HasMaxLength(2)
                .HasColumnName("TDPP_IdTipoDocumento");
            entity.Property(e => e.TdppActivo).HasColumnName("TDPP_Activo");
            entity.Property(e => e.TdppDescripcion)
                .HasMaxLength(50)
                .HasColumnName("TDPP_Descripcion");
            entity.Property(e => e.TdppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("TDPP_FechaCreacion");
            entity.Property(e => e.TdppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("TDPP_UsuarioCreacion");
        });

        modelBuilder.Entity<TipoPrepagoPrp>(entity =>
        {
            entity.HasKey(e => e.TppIdTipoPrepago).HasName("PRIMARY");

            entity.ToTable("TipoPrepago_PRP");

            entity.Property(e => e.TppIdTipoPrepago).HasColumnName("TPP_IdTipoPrepago");
            entity.Property(e => e.TppActivo).HasColumnName("TPP_Activo");
            entity.Property(e => e.TppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("TPP_FechaCreacion");
            entity.Property(e => e.TppNombre)
                .HasMaxLength(50)
                .HasColumnName("TPP_Nombre");
            entity.Property(e => e.TppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("TPP_UsuarioCreacion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
