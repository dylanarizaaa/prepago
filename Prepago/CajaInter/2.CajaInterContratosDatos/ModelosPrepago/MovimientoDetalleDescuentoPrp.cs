using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class MovimientoDetalleDescuentoPrp
{
    public long MppddIdMovimientoDetalleDescuento { get; set; }

    public long MppddIdMovimientoDetalle { get; set; }

    public string? MppddTipoDescuento { get; set; }

    public decimal? MppddPorcentaje { get; set; }

    public DateTime MppddFechaCreacion { get; set; }

    public string MppddUsuarioCreacion { get; set; } = null!;

    public virtual MovimientoDetallePrp MppddIdMovimientoDetalleNavigation { get; set; } = null!;
}
