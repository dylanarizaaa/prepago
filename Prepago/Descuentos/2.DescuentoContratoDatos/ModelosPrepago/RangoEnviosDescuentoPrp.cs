using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class RangoEnviosDescuentoPrp
{
    public int RedIdRango { get; set; }

    public int RedIdPeriodo { get; set; }

    public int RedRangoDesde { get; set; }

    public int RedRangoHasta { get; set; }

    public decimal RedRangoDesdePromedio { get; set; }

    public decimal RedRangoHastaPromedio { get; set; }

    public DateTime RedFechaCreacion { get; set; }

    public string RedUsuarioCreacion { get; set; } = null!;

    public DateTime? RedFechaModificacion { get; set; }

    public string? RedUsuarioModificacion { get; set; }

    public virtual ICollection<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; } = new List<DescuentoInterPayPrp>();

    public virtual ICollection<RangoConceptoDescuentoPrp> RangoConceptoDescuentoPrps { get; set; } = new List<RangoConceptoDescuentoPrp>();

    public virtual PeriodoEnviosDescuentoPrp RedIdPeriodoNavigation { get; set; } = null!;
}
