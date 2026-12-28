using System;
using System.Collections.Generic;

namespace _2.CajaInterContratosDatos.ModelosPrepago;

public partial class MovimientoDetallePrp
{
    public long MppdIdMovimientoDetalle { get; set; }

    public long MppIdMovimiento { get; set; }

    public int? MppdIdLineaProducto { get; set; }

    public string? MppdCodigoProducto { get; set; }

    public decimal? MppdValorOriginal { get; set; }

    public decimal? MppdValorFinal { get; set; }

    public DateTime MppdFechaCreacion { get; set; }

    public string MppdUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<MovimientoDetalleDescuentoPrp> MovimientoDetalleDescuentoPrps { get; set; } = new List<MovimientoDetalleDescuentoPrp>();

    public virtual MovimientoPrp MppIdMovimientoNavigation { get; set; } = null!;
}
