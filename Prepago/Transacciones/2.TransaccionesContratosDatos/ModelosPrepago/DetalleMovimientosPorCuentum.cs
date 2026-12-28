using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class DetalleMovimientosPorCuentum
{
    public long IdMovimiento { get; set; }

    public long IdPrePagoCliente { get; set; }

    public DateTime Fecha { get; set; }

    public string DescripcionCorta { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal? Valor { get; set; }

    public string? BancoTransferencia { get; set; }

    public string? TipoCuentaTransferencia { get; set; }

    public string? NumeroCuentaTransferencia { get; set; }

    public string? DetallePago { get; set; }

    public string? NumeroAprobacion { get; set; }

    public string? ClienteTransferencia { get; set; }

    public string? DocumentoClienteTransferencia { get; set; }

    public string? MotivoRechazo { get; set; }

    public short IdTipoMovimiento { get; set; }

    public string TipoMovimientoNombre { get; set; } = null!;

    public string TipoMovimientoDescripcion { get; set; } = null!;

    public string IdTipoDocumentoClientePrepago { get; set; } = null!;

    public string NumeroDocumentoClientePrepago { get; set; } = null!;

    public string? NombreClientePrepago { get; set; }

    public string NumeroUnicoClientePrepago { get; set; } = null!;

    public short IdTipoPrepago { get; set; }

    public int? IdEstadoMovimiento { get; set; }

    public string? EstadoMovimiento { get; set; }

    public string? Ppg { get; set; }
}
