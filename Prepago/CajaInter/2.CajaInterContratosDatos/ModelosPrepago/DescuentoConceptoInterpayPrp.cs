using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class DescuentoConceptoInterpayPrp
{
    public int DciIdDescuentoConcepto { get; set; }

    public int DciIdDescuento { get; set; }

    public int DciIdConcepto { get; set; }

    public decimal DciPorcentajeDescuento { get; set; }

    public DateTime? DciFechaVigencia { get; set; }

    public DateTime DciFechaCreacion { get; set; }

    public string? DciUsuarioCreacion { get; set; }

    public virtual ConceptoDescuentoPrp DciIdConceptoNavigation { get; set; } = null!;

    public virtual DescuentoInterPayPrp DciIdDescuentoNavigation { get; set; } = null!;
}
