using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class PeriodoEnviosDescuentoPrp
{
    public int PedIdPeriodo { get; set; }

    public int PedIdEstado { get; set; }

    public int PedIdForma { get; set; }

    public string? PedObservacion { get; set; }

    public DateTime PedFechaInicio { get; set; }

    public DateTime PedFechaFin { get; set; }

    public DateTime? PedFechaCreacion { get; set; }

    public DateTime? PedFechaModificacion { get; set; }

    public string PedUsuarioCreacion { get; set; } = null!;

    public string? PedUsuarioModificacion { get; set; }

    public virtual ICollection<HistorialEjecucionDescuentoAutomaticoPrp> HistorialEjecucionDescuentoAutomaticoPrps { get; set; } = new List<HistorialEjecucionDescuentoAutomaticoPrp>();

    public virtual EstadoPeriodoDescuentoPrp PedIdEstadoNavigation { get; set; } = null!;

    public virtual FormaDescuentoPrp PedIdFormaNavigation { get; set; } = null!;

    public virtual ICollection<RangoEnviosDescuentoPrp> RangoEnviosDescuentoPrps { get; set; } = new List<RangoEnviosDescuentoPrp>();
}
