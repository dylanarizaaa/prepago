using System;
using System.Collections.Generic;

namespace _2.SaldosContratosDatos.ModelosPrepago;

public partial class TipoMovimientoContablePrp
{
    public short TmcppIdTipoMovimientoContable { get; set; }

    public string TmcppNombre { get; set; } = null!;

    public DateTime TmcppFechaCreacion { get; set; }

    public string TmcppUsuarioCreacion { get; set; } = null!;

    public virtual ICollection<TipoMovimientoPrp> TipoMovimientoPrps { get; set; } = new List<TipoMovimientoPrp>();
}
