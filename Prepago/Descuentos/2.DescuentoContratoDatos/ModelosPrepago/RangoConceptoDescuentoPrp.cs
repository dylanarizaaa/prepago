using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class RangoConceptoDescuentoPrp
{
    public int RcdIdRango { get; set; }

    public int RcdIdConcepto { get; set; }

    public decimal RcdPorcentajeDescuento { get; set; }

    public DateTime RcdFechaCreacion { get; set; }

    public string RcdUsuarioCreacion { get; set; } = null!;

    public DateTime? RcdFechaModificacion { get; set; }

    public string? RcdUsuarioModificacion { get; set; }

    public virtual ConceptoDescuentoPrp RcdIdConceptoNavigation { get; set; } = null!;

    public virtual RangoEnviosDescuentoPrp RcdIdRangoNavigation { get; set; } = null!;
}
