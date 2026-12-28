using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class EstadoHistorialEjecucionPrp
{
    public short IdEstadoHistorial { get; set; }

    public string? NombreEstado { get; set; }

    public string? UsuarioCreacion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<HistorialEjecucionDescuentoAutomaticoPrp> HistorialEjecucionDescuentoAutomaticoPrps { get; set; } = new List<HistorialEjecucionDescuentoAutomaticoPrp>();
}
