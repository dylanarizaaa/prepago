using System;
using System.Collections.Generic;

namespace _2.TransaccionesContratosDatos.ModelosPrepago;

public partial class MovimientosCierreDiario
{
    public long MppIdMovimiento { get; set; }

    public short MppIdTipoMovimiento { get; set; }

    public string TmppNombre { get; set; } = null!;

    public decimal? ValorTotal { get; set; }

    public long TotalRegistrosMovimientoFecha { get; set; }
    public DateTime? FechaMovimientos { get; set; }

    public string? MppNumeroAprobacion { get; set; }

    public string? MppFranquiciaAprobacion { get; set; }
}
