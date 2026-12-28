using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class MovimientosPorCuentum
{
    public long IdPrePagoCliente { get; set; }

    public short IdTipoPrepago { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string NumeroDocumento { get; set; } = null!;

    public long IdMovimiento { get; set; }

    public decimal Valor { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public short IdTipoMovimiento { get; set; }
}
