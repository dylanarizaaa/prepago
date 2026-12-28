using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class PrepagoContext : DbContext
{
    public PrepagoContext()
    {
    }

    public PrepagoContext(DbContextOptions<PrepagoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BeneficiarioPrp> BeneficiarioPrps { get; set; }

    public virtual DbSet<CargaArchivosPrp> CargaArchivosPrps { get; set; }

    public virtual DbSet<ClientePrp> ClientePrps { get; set; }

    public virtual DbSet<CodigoTransaccionalPrepagoPrp> CodigoTransaccionalPrepagoPrps { get; set; }

    public virtual DbSet<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; }

    public virtual DbSet<DetalleCliente> DetalleClientes { get; set; }

    public virtual DbSet<DetalleMovimientosPorCuentum> DetalleMovimientosPorCuenta { get; set; }

    public virtual DbSet<EntidadesBancariasPrp> EntidadesBancariasPrps { get; set; }

    public virtual DbSet<EstadoMovimientoPrp> EstadoMovimientoPrps { get; set; }

    public virtual DbSet<EstadoPrepagoPrp> EstadoPrepagoPrps { get; set; }

    public virtual DbSet<LogBeneficiarioPrp> LogBeneficiarioPrps { get; set; }

    public virtual DbSet<LogIntegracionNovasoftPrp> LogIntegracionNovasoftPrps { get; set; }

    public virtual DbSet<LogMediosDePagoPrp> LogMediosDePagoPrps { get; set; }

    public virtual DbSet<LogPrepagoClientePrp> LogPrepagoClientePrps { get; set; }

    public virtual DbSet<MovimientoCajaInterpayPrp> MovimientoCajaInterpayPrps { get; set; }

    public virtual DbSet<MovimientoPrp> MovimientoPrps { get; set; }

    public virtual DbSet<MovimientosCierreDiario> MovimientosCierreDiarios { get; set; }

    public virtual DbSet<MovimientosPorCuentum> MovimientosPorCuenta { get; set; }

    public virtual DbSet<ParametrosPrepagoPrp> ParametrosPrepagoPrps { get; set; }

    public virtual DbSet<PreciosRecargaQrPrp> PreciosRecargaQrPrps { get; set; }

    public virtual DbSet<PrepagoClientePrp> PrepagoClientePrps { get; set; }

    public virtual DbSet<RecargaCodigoQrPrp> RecargaCodigoQrPrps { get; set; }

    public virtual DbSet<RecargaInterPayPrp> RecargaInterPayPrps { get; set; }

    public virtual DbSet<SaldoClientePrp> SaldoClientePrps { get; set; }

    public virtual DbSet<SolicitudTransferenciaPrp> SolicitudTransferenciaPrps { get; set; }

    public virtual DbSet<TipoCuentaPec> TipoCuentaPecs { get; set; }

    public virtual DbSet<TipoDocumentoPrp> TipoDocumentoPrps { get; set; }

    public virtual DbSet<TipoMovimientoContablePrp> TipoMovimientoContablePrps { get; set; }

    public virtual DbSet<TipoMovimientoPrp> TipoMovimientoPrps { get; set; }

    public virtual DbSet<TipoPrepagoPrp> TipoPrepagoPrps { get; set; }

    public virtual DbSet<VistaSaldoPorUsuario> VistaSaldoPorUsuarios { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BeneficiarioPrp>(entity =>
        {
            entity.HasKey(e => e.BppIdBeneficiario).HasName("PRIMARY");

            entity.ToTable("Beneficiario_PRP");

            entity.HasIndex(e => e.BppCodigoEntidad, "FK_Beneficiario_PRP_CodigoEntidad_PRP_idx");

            entity.HasIndex(e => e.PpcIdPrepagoCliente, "FK_Beneficiario_PRP_PrepagoCliente_PRP_idx");

            entity.HasIndex(e => e.IdTipoCuentaBancaria, "FK_Beneficiario_PRP_TipoCuenta_PRP_idx");

            entity.HasIndex(e => e.TdppIdTipoDocumento, "FK_Beneficiario_PRP_TipoDocumento_PRP_idx");

            entity.Property(e => e.BppIdBeneficiario).HasColumnName("BPP_IdBeneficiario");
            entity.Property(e => e.BppCodigoEntidad)
                .HasMaxLength(3)
                .HasColumnName("BPP_CodigoEntidad");
            entity.Property(e => e.BppEstado).HasColumnName("BPP_Estado");
            entity.Property(e => e.BppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("BPP_FechaCreacion");
            entity.Property(e => e.BppFechaModificacion)
                .HasColumnType("timestamp")
                .HasColumnName("BPP_FechaModificacion");
            entity.Property(e => e.BppFechaUltimaTransferencia)
                .HasColumnType("timestamp")
                .HasColumnName("BPP_FechaUltimaTransferencia");
            entity.Property(e => e.BppNumeroCuentaBancaria)
                .HasMaxLength(100)
                .HasColumnName("BPP_NumeroCuentaBancaria");
            entity.Property(e => e.BppNumeroDocumento)
                .HasMaxLength(20)
                .HasColumnName("BPP_NumeroDocumento");
            entity.Property(e => e.BppPrimerApellido)
                .HasMaxLength(100)
                .HasColumnName("BPP_PrimerApellido");
            entity.Property(e => e.BppPrimerNombre)
                .HasMaxLength(100)
                .HasColumnName("BPP_PrimerNombre");
            entity.Property(e => e.BppSegundoApellido)
                .HasMaxLength(100)
                .HasColumnName("BPP_SegundoApellido");
            entity.Property(e => e.BppSegundoNombre)
                .HasMaxLength(100)
                .HasColumnName("BPP_SegundoNombre");
            entity.Property(e => e.BppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("BPP_UsuarioCreacion");
            entity.Property(e => e.BppUsuarioModificacion)
                .HasMaxLength(50)
                .HasColumnName("BPP_UsuarioModificacion");
            entity.Property(e => e.PpcIdPrepagoCliente).HasColumnName("PPC_IdPrepagoCliente");
            entity.Property(e => e.TdppIdTipoDocumento)
                .HasMaxLength(50)
                .HasColumnName("TDPP_IdTipoDocumento");

            entity.HasOne(d => d.BppCodigoEntidadNavigation).WithMany(p => p.BeneficiarioPrps)
                .HasForeignKey(d => d.BppCodigoEntidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Beneficiario_PRP_CodigoEntidad_PRP");

            entity.HasOne(d => d.IdTipoCuentaBancariaNavigation).WithMany(p => p.BeneficiarioPrps)
                .HasForeignKey(d => d.IdTipoCuentaBancaria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Beneficiario_PRP_TipoCuenta_PRP");

            entity.HasOne(d => d.PpcIdPrepagoClienteNavigation).WithMany(p => p.BeneficiarioPrps)
                .HasForeignKey(d => d.PpcIdPrepagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Beneficiario_PRP_Cliente_PRP");

            entity.HasOne(d => d.TdppIdTipoDocumentoNavigation).WithMany(p => p.BeneficiarioPrps)
                .HasForeignKey(d => d.TdppIdTipoDocumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Beneficiario_PRP_TipoDocumento_PRP");
        });

        modelBuilder.Entity<CargaArchivosPrp>(entity =>
        {
            entity.HasKey(e => e.CapId).HasName("PRIMARY");

            entity.ToTable("CargaArchivos_PRP");

            entity.Property(e => e.CapId).HasColumnName("CAP_Id");
            entity.Property(e => e.CapDescripcion)
                .HasMaxLength(50)
                .HasColumnName("CAP_Descripcion");
            entity.Property(e => e.CapEstadoCarga)
                .HasColumnType("bit(1)")
                .HasColumnName("CAP_EstadoCarga");
            entity.Property(e => e.CapFechaCreacion)
                .HasColumnType("datetime")
                .HasColumnName("CAP_FechaCreacion");
            entity.Property(e => e.CapHasArchivo)
                .HasMaxLength(500)
                .HasColumnName("CAP_HasArchivo");
            entity.Property(e => e.CapTipoArchivo)
                .HasMaxLength(10)
                .HasColumnName("CAP_TipoArchivo");
            entity.Property(e => e.CapUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("CAP_UsuarioCreacion");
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

        modelBuilder.Entity<CodigoTransaccionalPrepagoPrp>(entity =>
        {
            entity.HasKey(e => e.CtpIdCodigo).HasName("PRIMARY");

            entity.ToTable("CodigoTransaccionalPrepago_PRP");

            entity.HasIndex(e => e.CtpIdPrePagoCliente, "CTP_IdPrePagoCliente");

            entity.Property(e => e.CtpIdCodigo).HasColumnName("CTP_IdCodigo");
            entity.Property(e => e.CtpCantidadCodigosTransaccionalesEnviados).HasColumnName("CTP_CantidadCodigosTransaccionalesEnviados");
            entity.Property(e => e.CtpCodigoConfirmacionTransaccional)
                .HasMaxLength(10)
                .HasColumnName("CTP_CodigoConfirmacionTransaccional");
            entity.Property(e => e.CtpCodigoConfirmacionValidado).HasColumnName("CTP_CodigoConfirmacionValidado");
            entity.Property(e => e.CtpEnviosCodigosTransaccionalesBloqueado).HasColumnName("CTP_EnviosCodigosTransaccionalesBloqueado");
            entity.Property(e => e.CtpFechaGeneracionCodigoTransaccional)
                .HasColumnType("datetime")
                .HasColumnName("CTP_FechaGeneracionCodigoTransaccional");
            entity.Property(e => e.CtpIdAplicacion).HasColumnName("CTP_IdAplicacion");
            entity.Property(e => e.CtpIdPrePagoCliente).HasColumnName("CTP_IdPrePagoCliente");
            entity.Property(e => e.CtpIntentosFallidosCodigoTransaccional).HasColumnName("CTP_IntentosFallidosCodigoTransaccional");
            entity.Property(e => e.CtpUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("CTP_UsuarioCreacion");

            entity.HasOne(d => d.CtpIdPrePagoClienteNavigation).WithMany(p => p.CodigoTransaccionalPrepagoPrps)
                .HasForeignKey(d => d.CtpIdPrePagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CodigoTransaccionalPrepago_PRP_ibfk_1");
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
        });

        modelBuilder.Entity<DetalleCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DetalleCliente");

            entity.Property(e => e.CodigoConfirmacionTransaccional).HasMaxLength(10);
            entity.Property(e => e.CorreoElectronico).HasMaxLength(200);
            entity.Property(e => e.FechaGeneracionCodigoTransaccional).HasColumnType("datetime");
            entity.Property(e => e.IdCodigo).HasDefaultValueSql("'0'");
            entity.Property(e => e.NumeroBolsillo).HasMaxLength(10);
            entity.Property(e => e.NumeroCelular).HasMaxLength(12);
            entity.Property(e => e.NumeroDocumento).HasMaxLength(20);
            entity.Property(e => e.PrimerApellido).HasMaxLength(100);
            entity.Property(e => e.PrimerNombre).HasMaxLength(100);
            entity.Property(e => e.SegundoApellido).HasMaxLength(100);
            entity.Property(e => e.SegundoNombre).HasMaxLength(100);
            entity.Property(e => e.TipoDocumento).HasMaxLength(2);
        });

        modelBuilder.Entity<DetalleMovimientosPorCuentum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("DetalleMovimientosPorCuenta");

            entity.Property(e => e.BancoTransferencia).HasMaxLength(50);
            entity.Property(e => e.ClienteTransferencia).HasMaxLength(200);
            entity.Property(e => e.Descripcion).HasMaxLength(100);
            entity.Property(e => e.DescripcionCorta).HasMaxLength(50);
            entity.Property(e => e.DetallePago).HasColumnType("text");
            entity.Property(e => e.DocumentoClienteTransferencia).HasMaxLength(20);
            entity.Property(e => e.EstadoMovimiento).HasMaxLength(20);
            entity.Property(e => e.Fecha).HasColumnType("timestamp");
            entity.Property(e => e.IdTipoDocumentoClientePrepago).HasMaxLength(2);
            entity.Property(e => e.MotivoRechazo).HasMaxLength(200);
            entity.Property(e => e.NombreClientePrepago).HasMaxLength(404);
            entity.Property(e => e.NumeroAprobacion).HasMaxLength(20);
            entity.Property(e => e.NumeroCuentaTransferencia).HasMaxLength(200);
            entity.Property(e => e.NumeroDocumentoClientePrepago).HasMaxLength(20);
            entity.Property(e => e.NumeroUnicoClientePrepago).HasMaxLength(10);
            entity.Property(e => e.Ppg).HasMaxLength(20);
            entity.Property(e => e.TipoCuentaTransferencia).HasMaxLength(20);
            entity.Property(e => e.TipoMovimientoDescripcion).HasMaxLength(50);
            entity.Property(e => e.TipoMovimientoNombre).HasMaxLength(50);
            entity.Property(e => e.Valor).HasPrecision(10);
        });

        modelBuilder.Entity<EntidadesBancariasPrp>(entity =>
        {
            entity.HasKey(e => e.EntCodigoEntidad).HasName("PRIMARY");

            entity.ToTable("EntidadesBancarias_PRP");

            entity.Property(e => e.EntCodigoEntidad)
                .HasMaxLength(3)
                .HasColumnName("ENT_CodigoEntidad");
            entity.Property(e => e.EntEstado).HasColumnName("ENT_Estado");
            entity.Property(e => e.EntFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("ENT_FechaCreacion");
            entity.Property(e => e.EntNombreEntidad)
                .HasMaxLength(150)
                .HasColumnName("ENT_NombreEntidad");
            entity.Property(e => e.EntUsuarioCreacion)
                .HasMaxLength(200)
                .HasColumnName("ENT_UsuarioCreacion");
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

        modelBuilder.Entity<LogBeneficiarioPrp>(entity =>
        {
            entity.HasKey(e => e.LbpIdLogBeneficiario).HasName("PRIMARY");

            entity.ToTable("LogBeneficiario_PRP");

            entity.HasIndex(e => e.BppIdBeneficiario, "FK_LogBeneficiario_PRP_Beneficiario_PRP_idx");

            entity.HasIndex(e => e.BppCodigoEntidad, "FK_LogBeneficiario_PRP_CodigoEntidad_PRP_idx");

            entity.HasIndex(e => e.PpcIdPrepagoCliente, "FK_LogBeneficiario_PRP_PrepagoCliente_PRP_idx");

            entity.HasIndex(e => e.TbcIdTipoCuentaBancaria, "FK_LogBeneficiario_PRP_TipoCuenta_PRP_idx");

            entity.HasIndex(e => e.TdppIdTipoDocumento, "FK_LogBeneficiario_PRP_TipoDocumento_PRP_idx");

            entity.Property(e => e.LbpIdLogBeneficiario)
                .ValueGeneratedOnAdd()
                .HasColumnName("LBP_IdLogBeneficiario");
            entity.Property(e => e.BppCodigoEntidad)
                .HasMaxLength(3)
                .HasColumnName("BPP_CodigoEntidad");
            entity.Property(e => e.BppIdBeneficiario).HasColumnName("BPP_IdBeneficiario");
            entity.Property(e => e.LbpFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("LBP_FechaCreacion");
            entity.Property(e => e.LbpFechaLog)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("LBP_FechaLog");
            entity.Property(e => e.LbpFechaModificacion)
                .HasColumnType("timestamp")
                .HasColumnName("LBP_FechaModificacion");
            entity.Property(e => e.LbpFechaUltimaTransferencia)
                .HasColumnType("timestamp")
                .HasColumnName("LBP_FechaUltimaTransferencia");
            entity.Property(e => e.LbpNumeroCuentaBancaria)
                .HasMaxLength(100)
                .HasColumnName("LBP_NumeroCuentaBancaria");
            entity.Property(e => e.LbpNumeroDocumento)
                .HasMaxLength(20)
                .HasColumnName("LBP_NumeroDocumento");
            entity.Property(e => e.LbpPrimerApellido)
                .HasMaxLength(100)
                .HasColumnName("LBP_PrimerApellido");
            entity.Property(e => e.LbpPrimerNombre)
                .HasMaxLength(100)
                .HasColumnName("LBP_PrimerNombre");
            entity.Property(e => e.LbpSegundoApellido)
                .HasMaxLength(100)
                .HasColumnName("LBP_SegundoApellido");
            entity.Property(e => e.LbpSegundoNombre)
                .HasMaxLength(100)
                .HasColumnName("LBP_SegundoNombre");
            entity.Property(e => e.LbpUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("LBP_UsuarioCreacion");
            entity.Property(e => e.LbpUsuarioModificacion)
                .HasMaxLength(50)
                .HasColumnName("LBP_UsuarioModificacion");
            entity.Property(e => e.PpcIdPrepagoCliente).HasColumnName("PPC_IdPrepagoCliente");
            entity.Property(e => e.TbcIdTipoCuentaBancaria).HasColumnName("TBC_IdTipoCuentaBancaria");
            entity.Property(e => e.TdppIdTipoDocumento)
                .HasMaxLength(50)
                .HasColumnName("TDPP_IdTipoDocumento");

            entity.HasOne(d => d.BppCodigoEntidadNavigation).WithMany(p => p.LogBeneficiarioPrps)
                .HasForeignKey(d => d.BppCodigoEntidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LogBeneficiario_PRP_CodigoEntidad_PRP");

            entity.HasOne(d => d.BppIdBeneficiarioNavigation).WithMany(p => p.LogBeneficiarioPrps)
                .HasForeignKey(d => d.BppIdBeneficiario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LogBeneficiario_PRP_Beneficiario_PRP");

            entity.HasOne(d => d.PpcIdPrepagoClienteNavigation).WithMany(p => p.LogBeneficiarioPrps)
                .HasForeignKey(d => d.PpcIdPrepagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LogBeneficiario_PRP_Cliente_PRP");

            entity.HasOne(d => d.TbcIdTipoCuentaBancariaNavigation).WithMany(p => p.LogBeneficiarioPrps)
                .HasForeignKey(d => d.TbcIdTipoCuentaBancaria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LogBeneficiario_PRP_TipoCuenta_PRP");

            entity.HasOne(d => d.TdppIdTipoDocumentoNavigation).WithMany(p => p.LogBeneficiarioPrps)
                .HasForeignKey(d => d.TdppIdTipoDocumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LogBeneficiario_PRP_TipoDocumento_PRP");
        });

        modelBuilder.Entity<LogIntegracionNovasoftPrp>(entity =>
        {
            entity.HasKey(e => e.LnpIdLogIntegracionNovasoft).HasName("PRIMARY");

            entity.ToTable("LogIntegracionNovasoft_PRP");

            entity.HasIndex(e => e.LnpIdSolicitudTransferencia, "LNP_IdSolicitudTransferencia");

            entity.Property(e => e.LnpIdLogIntegracionNovasoft).HasColumnName("LNP_IdLogIntegracionNovasoft");
            entity.Property(e => e.LnpFechaTransaccion)
                .HasColumnType("timestamp")
                .HasColumnName("LNP_FechaTransaccion");
            entity.Property(e => e.LnpIdSolicitudTransferencia).HasColumnName("LNP_IdSolicitudTransferencia");
            entity.Property(e => e.LnpRequest).HasColumnName("LNP_Request");
            entity.Property(e => e.LnpResponse).HasColumnName("LNP_Response");
            entity.Property(e => e.LnpStatusCode).HasColumnName("LNP_StatusCode");
            entity.Property(e => e.LnpTipoPeticion)
                .HasMaxLength(30)
                .HasColumnName("LNP_TipoPeticion");

            entity.HasOne(d => d.LnpIdSolicitudTransferenciaNavigation).WithMany(p => p.LogIntegracionNovasoftPrps)
                .HasForeignKey(d => d.LnpIdSolicitudTransferencia)
                .HasConstraintName("LogIntegracionNovasoft_PRP_ibfk_1");
        });

        modelBuilder.Entity<LogMediosDePagoPrp>(entity =>
        {
            entity.HasKey(e => e.LmpIdLogMedioDePago).HasName("PRIMARY");

            entity.ToTable("LogMediosDePago_PRP");

            entity.HasIndex(e => e.LmpIdPrepagoCliente, "FK_LogMediosDePago_PrepagoCliente");

            entity.HasIndex(e => e.LmpIdMovimiento, "LMP_IdMovimiento");

            entity.Property(e => e.LmpIdLogMedioDePago).HasColumnName("LMP_IdLogMedioDePago");
            entity.Property(e => e.LmpFechaTransaccion)
                .HasColumnType("timestamp")
                .HasColumnName("LMP_FechaTransaccion");
            entity.Property(e => e.LmpIdMovimiento).HasColumnName("LMP_IdMovimiento");
            entity.Property(e => e.LmpIdPrepagoCliente).HasColumnName("LMP_IdPrepagoCliente");
            entity.Property(e => e.LmpRequest).HasColumnName("LMP_Request");
            entity.Property(e => e.LmpResponse).HasColumnName("LMP_Response");
            entity.Property(e => e.LmpStatusCode).HasColumnName("LMP_StatusCode");
            entity.Property(e => e.LmpTipoPeticion)
                .HasMaxLength(30)
                .HasColumnName("LMP_TipoPeticion");

            entity.HasOne(d => d.LmpIdMovimientoNavigation).WithMany(p => p.LogMediosDePagoPrps)
                .HasForeignKey(d => d.LmpIdMovimiento)
                .HasConstraintName("LogMediosDePago_PRP_ibfk_1");

            entity.HasOne(d => d.LmpIdPrepagoClienteNavigation).WithMany(p => p.LogMediosDePagoPrps)
                .HasForeignKey(d => d.LmpIdPrepagoCliente)
                .HasConstraintName("FK_LogMediosDePago_PrepagoCliente");
        });

        modelBuilder.Entity<LogPrepagoClientePrp>(entity =>
        {
            entity.HasKey(e => e.LppcIdLogPrepagoCliente).HasName("PRIMARY");

            entity.ToTable("LogPrepagoCliente_PRP");

            entity.HasIndex(e => e.LppcIdPrepagoCliente, "LPPC_IdPrepagoCliente");

            entity.Property(e => e.LppcIdLogPrepagoCliente).HasColumnName("LPPC_IdLogPrepagoCliente");
            entity.Property(e => e.LppcFecha)
                .HasColumnType("timestamp")
                .HasColumnName("LPPC_Fecha");
            entity.Property(e => e.LppcIdEstadoPrepagoValorNuevo).HasColumnName("LPPC_IdEstadoPrepagoValorNuevo");
            entity.Property(e => e.LppcIdEstadoPrepagoValorOriginal).HasColumnName("LPPC_IdEstadoPrepagoValorOriginal");
            entity.Property(e => e.LppcIdPrepagoCliente).HasColumnName("LPPC_IdPrepagoCliente");
            entity.Property(e => e.LppcIdTipoPrepagoValorNuevo).HasColumnName("LPPC_IdTipoPrepagoValorNuevo");
            entity.Property(e => e.LppcIdTipoPrepagoValorOriginal).HasColumnName("LPPC_IdTipoPrepagoValorOriginal");
            entity.Property(e => e.LppcUsuarioRegistro)
                .HasMaxLength(50)
                .HasColumnName("LPPC_UsuarioRegistro");

            entity.HasOne(d => d.LppcIdPrepagoClienteNavigation).WithMany(p => p.LogPrepagoClientePrps)
                .HasForeignKey(d => d.LppcIdPrepagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("LogPrepagoCliente_PRP_ibfk_1");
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

            entity.HasOne(d => d.MppIdPrePagoClienteNavigation).WithMany(p => p.MovimientoPrps)
                .HasForeignKey(d => d.MppIdPrePagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Movimiento_PRP_ibfk_2");

            entity.HasOne(d => d.MppIdTipoMovimientoNavigation).WithMany(p => p.MovimientoPrps)
                .HasForeignKey(d => d.MppIdTipoMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Movimiento_PRP_ibfk_1");
        });

        modelBuilder.Entity<MovimientosCierreDiario>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("MovimientosCierreDiario");

            entity.Property(e => e.FechaMovimientos).HasColumnType("date");
            entity.Property(e => e.MppFranquiciaAprobacion)
                .HasMaxLength(100)
                .HasColumnName("MPP_FranquiciaAprobacion");
            entity.Property(e => e.MppIdMovimiento).HasColumnName("MPP_IdMovimiento");
            entity.Property(e => e.MppIdTipoMovimiento).HasColumnName("MPP_IdTipoMovimiento");
            entity.Property(e => e.MppNumeroAprobacion)
                .HasMaxLength(43)
                .HasColumnName("MPP_NumeroAprobacion");
            entity.Property(e => e.TmppNombre)
                .HasMaxLength(50)
                .HasColumnName("TMPP_Nombre");
            entity.Property(e => e.ValorTotal).HasPrecision(10);
        });

        modelBuilder.Entity<MovimientosPorCuentum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("MovimientosPorCuenta");

            entity.Property(e => e.FechaMovimiento).HasColumnType("timestamp");
            entity.Property(e => e.NumeroDocumento).HasMaxLength(20);
            entity.Property(e => e.TipoDocumento).HasMaxLength(2);
            entity.Property(e => e.Valor).HasPrecision(10);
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

        modelBuilder.Entity<PreciosRecargaQrPrp>(entity =>
        {
            entity.HasKey(e => e.PrpIdPrecioRecargaQr).HasName("PRIMARY");

            entity.ToTable("PreciosRecargaQR_PRP");

            entity.Property(e => e.PrpIdPrecioRecargaQr).HasColumnName("PRP_IdPrecioRecargaQR");
            entity.Property(e => e.PrpPrecioRecargaQr)
                .HasPrecision(10)
                .HasColumnName("PRP_PrecioRecargaQR");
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

        modelBuilder.Entity<RecargaCodigoQrPrp>(entity =>
        {
            entity.HasKey(e => e.RcpIdRecargaCodigoQr).HasName("PRIMARY");

            entity.ToTable("RecargaCodigoQR_PRP");

            entity.HasIndex(e => e.RcpIdPrePagoCliente, "RCP_IdPrePagoCliente");

            entity.Property(e => e.RcpIdRecargaCodigoQr).HasColumnName("RCP_IdRecargaCodigoQR");
            entity.Property(e => e.RcpEntidadMedioPago)
                .HasMaxLength(50)
                .HasColumnName("RCP_EntidadMedioPago");
            entity.Property(e => e.RcpEstado).HasColumnName("RCP_Estado");
            entity.Property(e => e.RcpFecha)
                .HasColumnType("timestamp")
                .HasColumnName("RCP_Fecha");
            entity.Property(e => e.RcpIdGeneracionCodigosQr).HasColumnName("RCP_IdGeneracionCodigosQR");
            entity.Property(e => e.RcpIdMovimiento).HasColumnName("RCP_IdMovimiento");
            entity.Property(e => e.RcpIdPrePagoCliente).HasColumnName("RCP_IdPrePagoCliente");
            entity.Property(e => e.RcpProcesado).HasColumnName("RCP_Procesado");
            entity.Property(e => e.RcpValor)
                .HasPrecision(10)
                .HasColumnName("RCP_Valor");

            entity.HasOne(d => d.RcpIdPrePagoClienteNavigation).WithMany(p => p.RecargaCodigoQrPrps)
                .HasForeignKey(d => d.RcpIdPrePagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("RecargaCodigoQR_PRP_ibfk_1");
        });

        modelBuilder.Entity<RecargaInterPayPrp>(entity =>
        {
            entity.HasKey(e => e.RipIdRecargaInterPay).HasName("PRIMARY");

            entity.ToTable("RecargaInterPay_PRP");

            entity.HasIndex(e => e.RipIdEstado, "fk_id_estado_movimiento");

            entity.HasIndex(e => e.RipIdMovimiento, "fk_id_movimiento");

            entity.HasIndex(e => e.RipIdPrePagoCliente, "fk_id_prepago_cliente");

            entity.HasIndex(e => e.RipIdTipoMovimiento, "fk_id_tipo_movimiento");

            entity.Property(e => e.RipIdRecargaInterPay).HasColumnName("RIP_IdRecargaInterPay");
            entity.Property(e => e.RipFecha)
                .HasColumnType("timestamp")
                .HasColumnName("RIP_Fecha");
            entity.Property(e => e.RipFormToken)
                .HasColumnType("text")
                .HasColumnName("RIP_FormToken");
            entity.Property(e => e.RipIdEstado).HasColumnName("RIP_IdEstado");
            entity.Property(e => e.RipIdMovimiento).HasColumnName("RIP_IdMovimiento");
            entity.Property(e => e.RipIdPrePagoCliente).HasColumnName("RIP_IdPrePagoCliente");
            entity.Property(e => e.RipIdRecargaMedioDePago).HasColumnName("RIP_IdRecargaMedioDePago");
            entity.Property(e => e.RipIdTipoMovimiento).HasColumnName("RIP_IdTipoMovimiento");
            entity.Property(e => e.RipValor)
                .HasPrecision(10)
                .HasColumnName("RIP_Valor");

            entity.HasOne(d => d.RipIdEstadoNavigation).WithMany(p => p.RecargaInterPayPrps)
                .HasForeignKey(d => d.RipIdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_id_estado_movimiento");

            entity.HasOne(d => d.RipIdMovimientoNavigation).WithMany(p => p.RecargaInterPayPrps)
                .HasForeignKey(d => d.RipIdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_id_movimiento");

            entity.HasOne(d => d.RipIdPrePagoClienteNavigation).WithMany(p => p.RecargaInterPayPrps)
                .HasForeignKey(d => d.RipIdPrePagoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_id_prepago_cliente");

            entity.HasOne(d => d.RipIdTipoMovimientoNavigation).WithMany(p => p.RecargaInterPayPrps)
                .HasForeignKey(d => d.RipIdTipoMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_id_tipo_movimiento");
        });

        modelBuilder.Entity<SaldoClientePrp>(entity =>
        {
            entity.HasKey(e => e.ScIdPrepagoCliente).HasName("PRIMARY");

            entity.ToTable("SaldoCliente_PRP");

            entity.HasIndex(e => e.ScIdCliente, "idx_SC_IdCliente");

            entity.Property(e => e.ScIdPrepagoCliente).HasColumnName("SC_IdPrepagoCliente");
            entity.Property(e => e.ScFechaUltimaActualizacion)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime")
                .HasColumnName("SC_FechaUltimaActualizacion");
            entity.Property(e => e.ScIdCliente).HasColumnName("SC_IdCliente");
            entity.Property(e => e.ScIdTipoPrepago).HasColumnName("SC_IdTipoPrepago");
            entity.Property(e => e.ScSaldo).HasColumnName("SC_Saldo");

            entity.HasOne(d => d.ScIdClienteNavigation).WithMany(p => p.SaldoClientePrps)
                .HasForeignKey(d => d.ScIdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SaldoCliente_PRP_ibfk_2");

            entity.HasOne(d => d.ScIdPrepagoClienteNavigation).WithOne(p => p.SaldoClientePrp)
                .HasForeignKey<SaldoClientePrp>(d => d.ScIdPrepagoCliente)
                .HasConstraintName("SaldoCliente_PRP_ibfk_1");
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

        modelBuilder.Entity<TipoCuentaPec>(entity =>
        {
            entity.HasKey(e => e.TcbIdTipoCuenta).HasName("PRIMARY");

            entity.ToTable("TipoCuenta_PEC");

            entity.Property(e => e.TcbIdTipoCuenta).HasColumnName("TCB_IdTipoCuenta");
            entity.Property(e => e.TcbActivo).HasColumnName("TCB_Activo");
            entity.Property(e => e.TcbFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("TCB_FechaCreacion");
            entity.Property(e => e.TcbNombreTipoCuenta)
                .HasMaxLength(50)
                .HasColumnName("TCB_NombreTipoCuenta");
            entity.Property(e => e.TcbUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("TCB_UsuarioCreacion");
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

        modelBuilder.Entity<TipoMovimientoContablePrp>(entity =>
        {
            entity.HasKey(e => e.TmcppIdTipoMovimientoContable).HasName("PRIMARY");

            entity.ToTable("TipoMovimientoContable_PRP");

            entity.Property(e => e.TmcppIdTipoMovimientoContable).HasColumnName("TMCPP_IdTipoMovimientoContable");
            entity.Property(e => e.TmcppFechaCreacion)
                .HasColumnType("timestamp")
                .HasColumnName("TMCPP_FechaCreacion");
            entity.Property(e => e.TmcppNombre)
                .HasMaxLength(50)
                .HasColumnName("TMCPP_Nombre");
            entity.Property(e => e.TmcppUsuarioCreacion)
                .HasMaxLength(50)
                .HasColumnName("TMCPP_UsuarioCreacion");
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

            entity.HasOne(d => d.TmppIdTipoMovimientoCajaInterPayNavigation).WithMany(p => p.TipoMovimientoPrpTmppIdTipoMovimientoCajaInterPayNavigations)
                .HasForeignKey(d => d.TmppIdTipoMovimientoCajaInterPay)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TipoMovimientoContable_PRP_ibfk_1");

            entity.HasOne(d => d.TmppIdTipoMovimientoContableNavigation).WithMany(p => p.TipoMovimientoPrpTmppIdTipoMovimientoContableNavigations)
                .HasForeignKey(d => d.TmppIdTipoMovimientoContable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TipoMovimiento_PRP_ibfk_1");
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

        modelBuilder.Entity<VistaSaldoPorUsuario>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Vista_SaldoPorUsuario");

            entity.Property(e => e.CppIdCliente).HasColumnName("CPP_IdCliente");
            entity.Property(e => e.CppIdTipoDocumento)
                .HasMaxLength(2)
                .HasColumnName("CPP_IdTipoDocumento");
            entity.Property(e => e.CppNumeroDocumento)
                .HasMaxLength(20)
                .HasColumnName("CPP_NumeroDocumento");
            entity.Property(e => e.PpcIdPrepagoCliente).HasColumnName("PPC_IdPrepagoCliente");
            entity.Property(e => e.PpcIdTipoPrepago).HasColumnName("PPC_IdTipoPrepago");
            entity.Property(e => e.ValorEnCaja).HasPrecision(32);
            entity.Property(e => e.ValorRecargaCanje).HasPrecision(32);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
