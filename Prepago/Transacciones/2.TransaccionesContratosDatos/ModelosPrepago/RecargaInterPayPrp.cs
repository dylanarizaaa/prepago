using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class RecargaInterPayPrp
{
    public long RipIdRecargaInterPay { get; set; }

    public long RipIdRecargaMedioDePago { get; set; }

    public long RipIdPrePagoCliente { get; set; }

    public short RipIdTipoMovimiento { get; set; }

    public short RipIdEstado { get; set; }

    public long RipIdMovimiento { get; set; }

    public decimal RipValor { get; set; }

    public DateTime RipFecha { get; set; }

    public string? RipFormToken { get; set; }

    public virtual EstadoMovimientoPrp RipIdEstadoNavigation { get; set; } = null!;

    public virtual MovimientoPrp RipIdMovimientoNavigation { get; set; } = null!;

    public virtual PrepagoClientePrp RipIdPrePagoClienteNavigation { get; set; } = null!;

    public virtual TipoMovimientoPrp RipIdTipoMovimientoNavigation { get; set; } = null!;
}
