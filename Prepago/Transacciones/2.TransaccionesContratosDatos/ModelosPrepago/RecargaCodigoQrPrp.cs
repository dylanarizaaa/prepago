using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class RecargaCodigoQrPrp
{
    public long RcpIdRecargaCodigoQr { get; set; }

    public long RcpIdPrePagoCliente { get; set; }

    public long RcpIdMovimiento { get; set; }

    public long RcpIdGeneracionCodigosQr { get; set; }

    public short RcpEstado { get; set; }

    public string? RcpEntidadMedioPago { get; set; }

    public decimal RcpValor { get; set; }

    public DateTime RcpFecha { get; set; }

    public sbyte RcpProcesado { get; set; }

    public virtual PrepagoClientePrp RcpIdPrePagoClienteNavigation { get; set; } = null!;
}
