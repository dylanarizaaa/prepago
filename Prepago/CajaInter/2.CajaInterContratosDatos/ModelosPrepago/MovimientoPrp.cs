using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class MovimientoPrp
{
    public long MppIdMovimiento { get; set; }

    public long MppIdPrePagoCliente { get; set; }

    public short MppIdTipoMovimiento { get; set; }

    public DateTime MppFecha { get; set; }

    public string MppDescripcionCorta { get; set; } = null!;

    public string MppDescripcion { get; set; } = null!;

    public decimal MppValor { get; set; }

    public string? MppBancoTransferencia { get; set; }

    public string? MppTipoCuentaTransferencia { get; set; }

    public string? MppNumeroCuentaTransferencia { get; set; }

    public string? MppDetallePago { get; set; }

    public string? MppNumeroAprobacion { get; set; }

    public string MppUsuarioCreacion { get; set; } = null!;

    public int MppIdAplicacion { get; set; }

    public string? MppClienteTransferencia { get; set; }

    public string? MppDocumentoClienteTransferencia { get; set; }

    public string? MppMotivoRechazo { get; set; }

    public ulong? MppReportadoAcajaBanco { get; set; }

    public long? MppIdMovimientoReverso { get; set; }

    public string? MppFranquiciaAprobacion { get; set; }

    /// <summary>
    /// Valor original Inter Pay completo sin descuento
    /// </summary>
    public decimal? MppValorOriginal { get; set; }

    public virtual ICollection<MovimientoCajaInterpayPrp> MovimientoCajaInterpayPrps { get; set; } = new List<MovimientoCajaInterpayPrp>();

    public virtual ICollection<MovimientoDetallePrp> MovimientoDetallePrps { get; set; } = new List<MovimientoDetallePrp>();

    public virtual PrepagoClientePrp MppIdPrePagoClienteNavigation { get; set; } = null!;

    public virtual TipoMovimientoPrp MppIdTipoMovimientoNavigation { get; set; } = null!;

    public virtual ICollection<SolicitudTransferenciaPrp> SolicitudTransferenciaPrps { get; set; } = new List<SolicitudTransferenciaPrp>();
}
