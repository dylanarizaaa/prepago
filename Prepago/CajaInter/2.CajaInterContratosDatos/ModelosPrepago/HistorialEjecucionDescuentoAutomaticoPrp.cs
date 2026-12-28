using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class HistorialEjecucionDescuentoAutomaticoPrp
{
    public int HedId { get; set; }

    public int HedIdPeriodo { get; set; }

    public DateTime HedFechaInicioPeriodo { get; set; }

    public DateTime HedFechaFinPeriodo { get; set; }

    public DateTime? HedFechaInicioEjecucion { get; set; }

    public DateTime? HedFechaFinEjecucion { get; set; }

    public short HedIdEstadoHistorialEjecucion { get; set; }

    public string HedUsuarioEjecutor { get; set; } = null!;

    public int HedRegistrosProcesados { get; set; }

    public virtual EstadoHistorialEjecucionPrp HedIdEstadoHistorialEjecucionNavigation { get; set; } = null!;

    public virtual PeriodoEnviosDescuentoPrp HedIdPeriodoNavigation { get; set; } = null!;
}
