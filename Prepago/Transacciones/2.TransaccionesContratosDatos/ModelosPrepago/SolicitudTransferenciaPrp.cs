using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class SolicitudTransferenciaPrp
{
    public long StpIdSolicitudTransferencia { get; set; }

    public long StpIdPrePagoCliente { get; set; }

    public long? StpIdMovimiento { get; set; }

    public decimal StpValor { get; set; }

    public string? StpBancoTransferencia { get; set; }

    public string? StpTipoCuentaTransferencia { get; set; }

    public string? StpNumeroCuentaTransferencia { get; set; }

    public string? StpClienteTransferencia { get; set; }

    public string? StpDocumentoClienteTransferencia { get; set; }

    public DateTime StpFechaSolicitud { get; set; }

    public DateTime? StpFechaPago { get; set; }

    public short StpIdEstadoMovimiento { get; set; }

    public string? StpIdSolicitudCpx { get; set; }

    public virtual ICollection<LogIntegracionNovasoftPrp> LogIntegracionNovasoftPrps { get; set; } = new List<LogIntegracionNovasoftPrp>();

    public virtual EstadoMovimientoPrp StpIdEstadoMovimientoNavigation { get; set; } = null!;

    public virtual MovimientoPrp? StpIdMovimientoNavigation { get; set; }

    public virtual PrepagoClientePrp StpIdPrePagoClienteNavigation { get; set; } = null!;
}
