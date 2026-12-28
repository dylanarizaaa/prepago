using System;
using System.Collections.Generic;

namespace _2.SaldosContratosDatos.ModelosPrepago;

public partial class MovimientosCierreDiario
{
    public short MppIdTipoMovimiento { get; set; }

    public string TmppNombre { get; set; } = null!;

    public decimal? ValorTotal { get; set; }

    public long TotalRegistrosMovimientoFecha { get; set; }

    public DateTime? FechaMovimientos { get; set; }
}
