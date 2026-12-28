using System;
using System.Collections.Generic;

namespace _2.DescuentoContratoDatos.ModelosPrepago;

public partial class ConceptoDescuentoPrp
{
    public int CdeIdConcepto { get; set; }

    public string CdeNombreConcepto { get; set; } = null!;

    public string? CdeDescripcionConcepto { get; set; }

    public string CdeCodigoConcepto { get; set; } = null!;

    public DateTime CdeFechaCreacion { get; set; }

    public DateTime? CdeFechaActualizacion { get; set; }

    public string CdrUsuarioCreacion { get; set; } = null!;

    public string? CdrUsuarioModificacion { get; set; }

    public sbyte CdeActivo { get; set; }

    public virtual ICollection<DescuentoConceptoInterpayPrp> DescuentoConceptoInterpayPrps { get; set; } = new List<DescuentoConceptoInterpayPrp>();

    public virtual ICollection<RangoConceptoDescuentoPrp> RangoConceptoDescuentoPrps { get; set; } = new List<RangoConceptoDescuentoPrp>();
}
