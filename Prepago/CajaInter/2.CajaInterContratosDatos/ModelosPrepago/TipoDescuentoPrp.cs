using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class TipoDescuentoPrp
{
    public short TdIdTipoDescuento { get; set; }

    public string TdNombre { get; set; } = null!;

    public string? TdCreadoPor { get; set; }

    public DateTime? TdFechaCreacion { get; set; }

    public virtual ICollection<DescuentoInterPayPrp> DescuentoInterPayPrps { get; set; } = new List<DescuentoInterPayPrp>();
}
